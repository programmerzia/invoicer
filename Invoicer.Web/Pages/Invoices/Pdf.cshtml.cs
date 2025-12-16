using Invoicer.Web.Data;
using Invoicer.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Invoicer.Web.Pages.Invoices
{
  public class PdfModel : PageModel
  {
    private readonly InvoiceRepository _repo;
    private readonly PdfService _pdf;
    public PdfModel(InvoiceRepository repo, PdfService pdf) { _repo = repo; _pdf = pdf; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
      var invoice = await _repo.GetAsync(id);
      if (invoice == null) return NotFound();
      var bytes = _pdf.Generate(invoice);
      return File(bytes, "application/pdf", $"invoice-{invoice.InvoiceNumber}.pdf");
    }
  }
}

