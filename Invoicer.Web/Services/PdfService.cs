using Invoicer.Web.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Text.Json;

namespace Invoicer.Web.Services
{
  public class PdfService
  {
    public byte[] Generate(Invoice invoice)
    {
      QuestPDF.Settings.License = LicenseType.Community;

      var biller = SafeJson(invoice.BillerJson);
      var billTo = SafeJson(invoice.BillToJson);
      var payment = SafeJson(invoice.PaymentJson);
      var settingsJson = string.IsNullOrWhiteSpace(invoice.SettingsJson) || invoice.SettingsJson == "{}" 
        ? "{\"showQuantity\":false,\"showSubtotal\":false,\"showTax\":false,\"showStatus\":true}" 
        : invoice.SettingsJson;
      var settings = SafeJson(settingsJson);
      var currencySymbol = CurrencyHelper.GetSymbol(invoice.Currency);

      var showQuantity = GetBoolSetting(settings, "showQuantity", false);
      var showSubtotal = GetBoolSetting(settings, "showSubtotal", false);
      var showTax = GetBoolSetting(settings, "showTax", false);
      var showStatus = GetBoolSetting(settings, "showStatus", true);

      return Document.Create(container =>
      {
        container.Page(page =>
        {
          page.Size(PageSizes.A4);
          page.Margin(40);
          page.DefaultTextStyle(x => x.FontSize(11));
          page.Content()
            .Column(col =>
            {
              col.Item().Row(r =>
              {
                r.RelativeItem().Text("INVOICE").FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                if (showStatus)
                {
                  r.ConstantItem(100).Padding(6).Background(invoice.Status == "Paid" ? Colors.Green.Lighten2 : Colors.Red.Lighten2).Column(c =>
                  {
                    c.Item().AlignCenter().AlignMiddle().Text(invoice.Status).FontSize(11).SemiBold();
                  });
                }
              });

              col.Item().Height(20);

              col.Item().Row(r =>
              {
                r.RelativeItem().Column(c =>
                {
                  c.Item().Text("Invoice Details").FontSize(12).SemiBold().FontColor(Colors.Grey.Darken1);
                  c.Item().PaddingTop(5).Text($"Invoice Number: {invoice.InvoiceNumber}");
                  c.Item().Text($"Invoice Date: {invoice.InvoiceDate:MMMM dd, yyyy}");
                  if (!string.IsNullOrWhiteSpace(invoice.Reference))
                    c.Item().Text($"Reference: {invoice.Reference}");
                });
              });

              col.Item().Height(15);

              col.Item().Row(r =>
              {
                r.RelativeItem().Column(c =>
                {
                  c.Item().Text("Billed To").FontSize(12).SemiBold().FontColor(Colors.Grey.Darken1);
                  c.Item().PaddingTop(5).Text(Value(billTo, "companyName")).SemiBold();
                  c.Item().Text(Value(billTo, "address")).FontColor(Colors.Grey.Darken1);
                  c.Item().Text($"Company Code: {Value(billTo, "companyCode")}").FontColor(Colors.Grey.Darken1);
                });
                r.RelativeItem().Column(c =>
                {
                  c.Item().Text("Bill From").FontSize(12).SemiBold().FontColor(Colors.Grey.Darken1);
                  c.Item().PaddingTop(5).Text(Value(biller, "name")).SemiBold();
                  c.Item().Text(Value(biller, "address")).FontColor(Colors.Grey.Darken1);
                  c.Item().Text($"Email: {Value(biller, "email")}").FontColor(Colors.Grey.Darken1);
                  if (!string.IsNullOrWhiteSpace(Value(biller, "phone")))
                    c.Item().Text($"Phone: {Value(biller, "phone")}").FontColor(Colors.Grey.Darken1);
                });
              });

              col.Item().Height(20);

              col.Item().Text("Service Details").FontSize(12).SemiBold().FontColor(Colors.Grey.Darken1);
              col.Item().Table(t =>
              {
                if (showQuantity)
                {
                  t.ColumnsDefinition(c =>
                  {
                    c.RelativeColumn(5);
                    c.RelativeColumn(2);
                    c.RelativeColumn(3);
                  });
                }
                else
                {
                  t.ColumnsDefinition(c =>
                  {
                    c.RelativeColumn(7);
                    c.RelativeColumn(3);
                  });
                }

                t.Header(h =>
                {
                  h.Cell().Padding(8).Text("Description").SemiBold();
                  if (showQuantity)
                    h.Cell().Padding(8).AlignRight().Text("Quantity").SemiBold();
                  h.Cell().Padding(8).AlignRight().Text($"Amount ({invoice.Currency})").SemiBold();
                });

                foreach (var item in invoice.Items)
                {
                  t.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(6).Text(item.Description);
                  if (showQuantity)
                    t.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(6).AlignRight().Text(item.Quantity.ToString("N2"));
                  t.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(6).AlignRight().Text(FormatAmount(item.UnitPrice, currencySymbol));
                }

                if (showSubtotal)
                {
                  t.Cell().BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(6).Text("Subtotal").SemiBold();
                  if (showQuantity)
                    t.Cell().BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(6);
                  t.Cell().BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(6).AlignRight().Text(FormatAmount(invoice.Subtotal, currencySymbol)).SemiBold();
                }

                if (showTax)
                {
                  t.Cell().BorderTop(showSubtotal ? 1 : 2).BorderColor(showSubtotal ? Colors.Grey.Lighten2 : Colors.Grey.Darken1).PaddingVertical(6).Text("Tax/VAT").SemiBold();
                  if (showQuantity)
                    t.Cell().BorderTop(showSubtotal ? 1 : 2).BorderColor(showSubtotal ? Colors.Grey.Lighten2 : Colors.Grey.Darken1).PaddingVertical(6);
                  t.Cell().BorderTop(showSubtotal ? 1 : 2).BorderColor(showSubtotal ? Colors.Grey.Lighten2 : Colors.Grey.Darken1).PaddingVertical(6).AlignRight().Text(FormatAmount(invoice.Tax, currencySymbol)).SemiBold();
                }

                var topBorder = (showSubtotal || showTax) ? 1 : 2;
                t.Cell().BorderTop(topBorder).BorderColor(Colors.Grey.Darken1).PaddingVertical(8).Text("Total").SemiBold();
                if (showQuantity)
                  t.Cell().BorderTop(topBorder).BorderColor(Colors.Grey.Darken1).PaddingVertical(8);
                t.Cell().BorderTop(topBorder).BorderColor(Colors.Grey.Darken1).PaddingVertical(8).AlignRight().Text(FormatAmount(invoice.Total, currencySymbol)).SemiBold();
              });

              col.Item().Height(20);

              col.Item().Text("Financial Summary").FontSize(12).SemiBold().FontColor(Colors.Grey.Darken1);
              col.Item().PaddingTop(5).Background(Colors.Grey.Lighten4).Padding(12).Row(r =>
              {
                r.RelativeItem().Text("Total Amount:").SemiBold();
                r.ConstantItem(200).AlignRight().Text(FormatAmount(invoice.Total, currencySymbol)).FontSize(14).SemiBold().FontColor(Colors.Blue.Darken2);
              });

              col.Item().Height(20);

              if (HasAnyPaymentInfo(payment))
              {
                col.Item().Text("Payment Information").FontSize(12).SemiBold().FontColor(Colors.Grey.Darken1);
                col.Item().PaddingTop(5).Column(c =>
                {
                  if (!string.IsNullOrWhiteSpace(Value(payment, "bankName")))
                    c.Item().Text($"Bank Name: {Value(payment, "bankName")}").FontColor(Colors.Grey.Darken1);
                  if (!string.IsNullOrWhiteSpace(Value(payment, "branch")))
                    c.Item().Text($"Branch: {Value(payment, "branch")}").FontColor(Colors.Grey.Darken1);
                  if (!string.IsNullOrWhiteSpace(Value(payment, "accountName")))
                    c.Item().Text($"Account Name: {Value(payment, "accountName")}").FontColor(Colors.Grey.Darken1);
                  if (!string.IsNullOrWhiteSpace(Value(payment, "accountNumber")))
                    c.Item().Text($"Account Number: {Value(payment, "accountNumber")}").FontColor(Colors.Grey.Darken1);
                  if (!string.IsNullOrWhiteSpace(Value(payment, "routingNumber")))
                    c.Item().Text($"Routing Number: {Value(payment, "routingNumber")}").FontColor(Colors.Grey.Darken1);
                  if (!string.IsNullOrWhiteSpace(Value(payment, "swiftCode")))
                    c.Item().Text($"Swift Code: {Value(payment, "swiftCode")}").FontColor(Colors.Grey.Darken1);
                  if (!string.IsNullOrWhiteSpace(Value(payment, "bankAddress")))
                    c.Item().Text($"Bank Address: {Value(payment, "bankAddress")}").FontColor(Colors.Grey.Darken1);
                });
              }
            });
        });
      }).GeneratePdf();
    }

    private static JsonElement SafeJson(string json)
    {
      try
      {
        return JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json).RootElement.Clone();
      }
      catch
      {
        return JsonDocument.Parse("{}").RootElement.Clone();
      }
    }

    private static string Value(JsonElement e, string prop)
    {
      if (e.ValueKind == JsonValueKind.Object && e.TryGetProperty(prop, out var v))
        return v.GetString() ?? "";
      return "";
    }

    private static string FormatAmount(decimal amount, string currencySymbol)
    {
      if (string.IsNullOrEmpty(currencySymbol))
        return amount.ToString("N2");
      return $"{currencySymbol}{amount:N2}";
    }

    private static bool HasAnyPaymentInfo(JsonElement payment)
    {
      return !string.IsNullOrWhiteSpace(Value(payment, "bankName")) ||
             !string.IsNullOrWhiteSpace(Value(payment, "branch")) ||
             !string.IsNullOrWhiteSpace(Value(payment, "accountName")) ||
             !string.IsNullOrWhiteSpace(Value(payment, "accountNumber")) ||
             !string.IsNullOrWhiteSpace(Value(payment, "routingNumber")) ||
             !string.IsNullOrWhiteSpace(Value(payment, "swiftCode")) ||
             !string.IsNullOrWhiteSpace(Value(payment, "bankAddress"));
    }

    private static bool GetBoolSetting(JsonElement settings, string key, bool defaultValue = false)
    {
      if (settings.ValueKind == JsonValueKind.Object && settings.TryGetProperty(key, out var v))
        return v.GetBoolean();
      return defaultValue;
    }
  }
}

