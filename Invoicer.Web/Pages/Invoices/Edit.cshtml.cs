using System.Text.Json;
using Invoicer.Web.Data;
using Invoicer.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Invoicer.Web.Pages.Invoices
{
  public class EditModel : PageModel
  {
    private readonly InvoiceRepository _repo;
    public EditModel(InvoiceRepository repo) { _repo = repo; }

    [BindProperty]
    public Invoice Input { get; set; } = new Invoice();

    [BindProperty]
    public List<CreateModel.ItemInput> Items { get; set; } = new();

    [BindProperty] public string BillerName { get; set; } = "";
    [BindProperty] public string BillerAddress { get; set; } = "";
    [BindProperty] public string BillerEmail { get; set; } = "";
    [BindProperty] public string BillerPhone { get; set; } = "";

    [BindProperty] public string BillToCompany { get; set; } = "";
    [BindProperty] public string BillToAddress { get; set; } = "";
    [BindProperty] public string BillToCode { get; set; } = "";

    [BindProperty] public string BankName { get; set; } = "";
    [BindProperty] public string BankBranch { get; set; } = "";
    [BindProperty] public string AccountName { get; set; } = "";
    [BindProperty] public string AccountNumber { get; set; } = "";
    [BindProperty] public string RoutingNumber { get; set; } = "";
    [BindProperty] public string SwiftCode { get; set; } = "";
    [BindProperty] public string BankAddress { get; set; } = "";

    [BindProperty]
    public bool ShowQuantity { get; set; } = false;
    [BindProperty]
    public bool ShowSubtotal { get; set; } = false;
    [BindProperty]
    public bool ShowTax { get; set; } = false;
    [BindProperty]
    public bool ShowStatus { get; set; } = true;

    public async Task<IActionResult> OnGetAsync(int id)
    {
      var inv = await _repo.GetAsync(id);
      if (inv == null) return NotFound();
      Input = inv;
      Items = inv.Items.Select(i => new CreateModel.ItemInput { Description = i.Description, Quantity = i.Quantity, UnitPrice = i.UnitPrice }).ToList();
      EnsureItemSlots();

      var biller = JsonDocument.Parse(string.IsNullOrWhiteSpace(inv.BillerJson) ? "{}" : inv.BillerJson).RootElement;
      BillerName = biller.TryGetProperty("name", out var bn) ? bn.GetString() ?? "" : "";
      BillerAddress = biller.TryGetProperty("address", out var ba) ? ba.GetString() ?? "" : "";
      BillerEmail = biller.TryGetProperty("email", out var be) ? be.GetString() ?? "" : "";
      BillerPhone = biller.TryGetProperty("phone", out var bp) ? bp.GetString() ?? "" : "";

      var billTo = JsonDocument.Parse(string.IsNullOrWhiteSpace(inv.BillToJson) ? "{}" : inv.BillToJson).RootElement;
      BillToCompany = billTo.TryGetProperty("companyName", out var bc) ? bc.GetString() ?? "" : "";
      BillToAddress = billTo.TryGetProperty("address", out var bta) ? bta.GetString() ?? "" : "";
      BillToCode = billTo.TryGetProperty("companyCode", out var btc) ? btc.GetString() ?? "" : "";

      var pay = JsonDocument.Parse(string.IsNullOrWhiteSpace(inv.PaymentJson) ? "{}" : inv.PaymentJson).RootElement;
      BankName = pay.TryGetProperty("bankName", out var p1) ? p1.GetString() ?? "" : "";
      BankBranch = pay.TryGetProperty("branch", out var p2) ? p2.GetString() ?? "" : "";
      AccountName = pay.TryGetProperty("accountName", out var p3) ? p3.GetString() ?? "" : "";
      AccountNumber = pay.TryGetProperty("accountNumber", out var p4) ? p4.GetString() ?? "" : "";
      RoutingNumber = pay.TryGetProperty("routingNumber", out var p5) ? p5.GetString() ?? "" : "";
      SwiftCode = pay.TryGetProperty("swiftCode", out var p6) ? p6.GetString() ?? "" : "";
      BankAddress = pay.TryGetProperty("bankAddress", out var p7) ? p7.GetString() ?? "" : "";

      var settingsJson = string.IsNullOrWhiteSpace(inv.SettingsJson) || inv.SettingsJson == "{}" 
        ? "{\"showQuantity\":false,\"showSubtotal\":false,\"showTax\":false,\"showStatus\":true}" 
        : inv.SettingsJson;
      var settings = JsonDocument.Parse(settingsJson).RootElement;
      ShowQuantity = settings.TryGetProperty("showQuantity", out var sq) && sq.GetBoolean();
      ShowSubtotal = settings.TryGetProperty("showSubtotal", out var ss) && ss.GetBoolean();
      ShowTax = settings.TryGetProperty("showTax", out var st) && st.GetBoolean();
      ShowStatus = settings.TryGetProperty("showStatus", out var sst) ? sst.GetBoolean() : true;

      return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
      Input.BillerJson = JsonSerializer.Serialize(new { name = BillerName, address = BillerAddress, email = BillerEmail, phone = BillerPhone });
      Input.BillToJson = JsonSerializer.Serialize(new { companyName = BillToCompany, address = BillToAddress, companyCode = BillToCode });
      Input.PaymentJson = JsonSerializer.Serialize(new { bankName = BankName, branch = BankBranch, accountName = AccountName, accountNumber = AccountNumber, routingNumber = RoutingNumber, swiftCode = SwiftCode, bankAddress = BankAddress });
      Input.SettingsJson = JsonSerializer.Serialize(new { showQuantity = ShowQuantity, showSubtotal = ShowSubtotal, showTax = ShowTax, showStatus = ShowStatus });

      // Ensure Reference is not null
      if (string.IsNullOrWhiteSpace(Input.Reference))
        Input.Reference = "";

      Input.Items = Items
        .Where(i => !string.IsNullOrWhiteSpace(i.Description))
        .Select(i => new InvoiceItem { Id = 0, InvoiceId = Input.Id, Description = i.Description.Trim(), Quantity = 1, UnitPrice = i.UnitPrice })
        .ToList();

      Input.Subtotal = Input.Items.Sum(i => i.UnitPrice);
      Input.Tax = 0m;
      Input.Total = Input.Subtotal + Input.Tax;
      Input.UpdatedAt = DateTime.UtcNow;

      await _repo.UpdateAsync(Input);
      return RedirectToPage("/Invoices/Details", new { id = Input.Id });
    }

    private void EnsureItemSlots()
    {
      if (Items.Count == 0) Items.Add(new CreateModel.ItemInput { Quantity = 1 });
    }
  }
}

