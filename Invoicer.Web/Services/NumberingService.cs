namespace Invoicer.Web.Services
{
  public class NumberingService
  {
    private int _next = 1;

    // Simple in-memory fallback; replace with DB-backed settings when needed
    public string NextInvoiceNumber()
    {
      var number = _next.ToString("000");
      _next++;
      return $"INV-{number}";
    }
  }
}

