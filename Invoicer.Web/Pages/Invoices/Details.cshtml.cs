using System.Text.Json;
using Invoicer.Web.Data;
using Invoicer.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Invoicer.Web.Pages.Invoices
{
  public class DetailsModel : PageModel
  {
    private readonly InvoiceRepository _repo;
    public DetailsModel(InvoiceRepository repo) { _repo = repo; }

    public Invoice? Data { get; set; }
    public JsonElement Biller { get; set; }
    public JsonElement BillTo { get; set; }
    public JsonElement Payment { get; set; }
    public JsonElement Settings { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
      Data = await _repo.GetAsync(id);
      if (Data == null) return NotFound();
      Biller = JsonDocument.Parse(string.IsNullOrWhiteSpace(Data.BillerJson) ? "{}" : Data.BillerJson).RootElement.Clone();
      BillTo = JsonDocument.Parse(string.IsNullOrWhiteSpace(Data.BillToJson) ? "{}" : Data.BillToJson).RootElement.Clone();
      Payment = JsonDocument.Parse(string.IsNullOrWhiteSpace(Data.PaymentJson) ? "{}" : Data.PaymentJson).RootElement.Clone();
      Settings = JsonDocument.Parse(string.IsNullOrWhiteSpace(Data.SettingsJson) || Data.SettingsJson == "{}" ? "{\"showQuantity\":false,\"showSubtotal\":false,\"showTax\":false,\"showStatus\":true}" : Data.SettingsJson).RootElement.Clone();
      return Page();
    }

    public bool GetSetting(string key, bool defaultValue = false)
    {
      if (Settings.ValueKind == JsonValueKind.Object && Settings.TryGetProperty(key, out var v))
        return v.GetBoolean();
      return defaultValue;
    }
  }
}

