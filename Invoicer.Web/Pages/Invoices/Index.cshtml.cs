using Invoicer.Web.Data;
using Invoicer.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Invoicer.Web.Pages.Invoices
{
  public class IndexModel : PageModel
  {
    private readonly InvoiceRepository _repo;
    public IndexModel(InvoiceRepository repo) { _repo = repo; }

    public List<Invoice> Items { get; set; } = new();

    public async Task OnGet()
    {
      Items = await _repo.ListAsync();
    }
  }
}

