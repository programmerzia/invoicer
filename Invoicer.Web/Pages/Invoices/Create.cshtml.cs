using System.Text.Json;
using Invoicer.Web.Data;
using Invoicer.Web.Models;
using Invoicer.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Invoicer.Web.Pages.Invoices
{
  public class CreateModel : PageModel
  {
    private readonly InvoiceRepository _repo;
    private readonly NumberingService _numbers;
    public CreateModel(InvoiceRepository repo, NumberingService numbers)
    {
      _repo = repo; _numbers = numbers;
    }

    [BindProperty]
    public Invoice Input { get; set; } = new Invoice();

    [BindProperty]
    public List<ItemInput> Items { get; set; } = new List<ItemInput> { new ItemInput { Quantity = 1 } };

    // JSON fields as simple strings
    [BindProperty]
    public string BillerName { get; set; } = "MD ZIAUR RAHMAN";
    [BindProperty]
    public string BillerAddress { get; set; } = "1039/6 Janiar bagan, Professor para – 5900 – Joypurhat Sadar, Joypurhat - Bangladesh";
    [BindProperty]
    public string BillerEmail { get; set; } = "programmerzia@gmail.com";
    [BindProperty]
    public string BillerPhone { get; set; } = "+8801718424859";

    [BindProperty]
    public string BillToCompany { get; set; } = "Osilion AS";
    [BindProperty]
    public string BillToAddress { get; set; } = "Lottenvegen 14, 2319 Hamar, Norway";
    [BindProperty]
    public string BillToCode { get; set; } = "MVA933953742";

    [BindProperty]
    public string BankName { get; set; } = "BRAC Bank PLC";
    [BindProperty]
    public string BankBranch { get; set; } = "Joypurhat SME Branch";
    [BindProperty]
    public string AccountName { get; set; } = "MD ZIAUR RAHMAN";
    [BindProperty]
    public string AccountNumber { get; set; } = "2601104259502001";
    [BindProperty]
    public string RoutingNumber { get; set; } = "060380407";
    [BindProperty]
    public string SwiftCode { get; set; } = "BRAKBDDH";
    [BindProperty]
    public string BankAddress { get; set; } = "";

    [BindProperty]
    public bool ShowQuantity { get; set; } = false;
    [BindProperty]
    public bool ShowSubtotal { get; set; } = false;
    [BindProperty]
    public bool ShowTax { get; set; } = false;
    [BindProperty]
    public bool ShowStatus { get; set; } = true;

    public void OnGet()
    {
      Input.InvoiceDate = DateTime.UtcNow.Date;
      Input.InvoiceNumber = _numbers.NextInvoiceNumber();
      
      // Ensure defaults are set
      if (string.IsNullOrWhiteSpace(BillToCompany))
        BillToCompany = "Osilion AS";
      if (string.IsNullOrWhiteSpace(BillToAddress))
        BillToAddress = "Lottenvegen 14, 2319 Hamar, Norway";
      if (string.IsNullOrWhiteSpace(BillToCode))
        BillToCode = "MVA933953742";
      if (string.IsNullOrWhiteSpace(BankBranch))
        BankBranch = "Joypurhat SME Branch";
      if (string.IsNullOrWhiteSpace(Input.Currency))
        Input.Currency = "USD";
      if (string.IsNullOrWhiteSpace(Input.SettingsJson) || Input.SettingsJson == "{}")
        Input.SettingsJson = "{\"showQuantity\":false,\"showSubtotal\":false,\"showTax\":false,\"showStatus\":true}";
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
        .Select(i => new InvoiceItem { Description = i.Description.Trim(), Quantity = 1, UnitPrice = i.UnitPrice })
        .ToList();

      Input.Subtotal = Input.Items.Sum(i => i.UnitPrice);
      Input.Tax = 0m;
      Input.Total = Input.Subtotal + Input.Tax;
      Input.UpdatedAt = DateTime.UtcNow;

      var id = await _repo.CreateAsync(Input);
      return RedirectToPage("/Invoices/Details", new { id });
    }

    public class ItemInput
    {
      public string Description { get; set; } = "";
      public decimal Quantity { get; set; } = 1;
      public decimal UnitPrice { get; set; }
    }
  }
}

