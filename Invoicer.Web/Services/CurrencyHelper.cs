namespace Invoicer.Web.Services
{
  public static class CurrencyHelper
  {
    public static string GetSymbol(string currencyCode)
    {
      return currencyCode?.ToUpper() switch
      {
        "USD" => "$",
        "EUR" => "€",
        "GBP" => "£",
        "BDT" => "৳",
        "NOK" => "kr",
        "SEK" => "kr",
        "DKK" => "kr",
        "JPY" => "¥",
        "CNY" => "¥",
        "INR" => "₹",
        "AUD" => "A$",
        "CAD" => "C$",
        _ => currencyCode ?? ""
      };
    }

    public static string FormatAmount(decimal amount, string currencyCode)
    {
      var symbol = GetSymbol(currencyCode);
      if (string.IsNullOrEmpty(symbol))
        return amount.ToString("N2");
      
      return $"{symbol}{amount:N2}";
    }
  }
}
