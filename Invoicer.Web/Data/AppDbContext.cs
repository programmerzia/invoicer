using Invoicer.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Invoicer.Web.Data
{
  public class AppDbContext : DbContext
  {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
      b.Entity<Invoice>().Property(x => x.Subtotal).HasColumnType("decimal(18,2)");
      b.Entity<Invoice>().Property(x => x.Tax).HasColumnType("decimal(18,2)");
      b.Entity<Invoice>().Property(x => x.Total).HasColumnType("decimal(18,2)");
      b.Entity<InvoiceItem>().Property(x => x.Quantity).HasColumnType("decimal(18,2)");
      b.Entity<InvoiceItem>().Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
    }
  }
}

