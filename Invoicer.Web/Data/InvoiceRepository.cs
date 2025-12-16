using Invoicer.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Invoicer.Web.Data
{
  public class InvoiceRepository
  {
    private readonly AppDbContext _db;
    public InvoiceRepository(AppDbContext db) { _db = db; }

    public Task<List<Invoice>> ListAsync() =>
      _db.Invoices.AsNoTracking().OrderByDescending(x => x.CreatedAt).ToListAsync();

    public Task<Invoice?> GetAsync(int id) =>
      _db.Invoices.Include(i => i.Items).FirstOrDefaultAsync(i => i.Id == id);

    public async Task<int> CreateAsync(Invoice invoice)
    {
      _db.Invoices.Add(invoice);
      await _db.SaveChangesAsync();
      return invoice.Id;
    }

    public async Task UpdateAsync(Invoice invoice)
    {
      var existing = await _db.Invoices.Include(i => i.Items).FirstOrDefaultAsync(i => i.Id == invoice.Id);
      if (existing == null) return;

      existing.InvoiceNumber = invoice.InvoiceNumber;
      existing.InvoiceDate = invoice.InvoiceDate;
      existing.Reference = invoice.Reference;
      existing.Currency = invoice.Currency;
      existing.Status = invoice.Status;
      existing.BillerJson = invoice.BillerJson;
      existing.BillToJson = invoice.BillToJson;
      existing.PaymentJson = invoice.PaymentJson;
      existing.SettingsJson = invoice.SettingsJson;
      existing.Subtotal = invoice.Subtotal;
      existing.Tax = invoice.Tax;
      existing.Total = invoice.Total;
      existing.UpdatedAt = invoice.UpdatedAt;

      _db.InvoiceItems.RemoveRange(existing.Items);
      existing.Items = invoice.Items;
      
      await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
      var entity = await _db.Invoices.Include(i => i.Items).FirstOrDefaultAsync(i => i.Id == id);
      if (entity == null) return;
      _db.InvoiceItems.RemoveRange(entity.Items);
      _db.Invoices.Remove(entity);
      await _db.SaveChangesAsync();
    }
  }
}

