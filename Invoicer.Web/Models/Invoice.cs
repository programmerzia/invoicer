namespace Invoicer.Web.Models
{
  public class Invoice
  {
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow.Date;
    public string Reference { get; set; } = "";
    public string Currency { get; set; } = "BDT";
    public string Status { get; set; } = "Unpaid";

    public string BillerJson { get; set; } = "{}";
    public string BillToJson { get; set; } = "{}";
    public string PaymentJson { get; set; } = "{}";
    public string SettingsJson { get; set; } = "{}";

    public List<InvoiceItem> Items { get; set; } = new();

    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
  }
}

