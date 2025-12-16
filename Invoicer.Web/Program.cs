using Invoicer.Web.Data;
using Invoicer.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(o =>
  o.UseSqlite($"Data Source={Path.Combine(AppContext.BaseDirectory, "app.db")}"));

builder.Services.AddScoped<InvoiceRepository>();
builder.Services.AddScoped<PdfService>();
builder.Services.AddScoped<NumberingService>();

var app = builder.Build();

// Initialize database (simple and reliable for local app)
var migrationTask = Task.Run(async () =>
{
  using (var scope = app.Services.CreateScope())
  {
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    
    // Add SettingsJson column if it doesn't exist (for existing databases)
    try
    {
      var connection = db.Database.GetDbConnection();
      if (connection.State != System.Data.ConnectionState.Open)
        await connection.OpenAsync();
      
      using var command = connection.CreateCommand();
      
      // Check if SettingsJson column exists
      command.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Invoices') WHERE name='SettingsJson'";
      var result = await command.ExecuteScalarAsync();
      
      if (result != null && Convert.ToInt32(result) == 0)
      {
        // Column doesn't exist, add it
        command.CommandText = "ALTER TABLE Invoices ADD COLUMN SettingsJson TEXT DEFAULT '{}'";
        await command.ExecuteNonQueryAsync();
      }
    }
    catch
    {
      // Ignore errors - column might already exist or table might not exist
    }
  }
});
migrationTask.GetAwaiter().GetResult();

if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Error");
  app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();

app.Run();

