# Invoicer - Simple Invoice Management System

A simple invoice management system built with ASP.NET Core 10 (preview) using Razor Pages for the frontend and SQLite for the database.

## Prerequisites

Before running this project, ensure you have the following installed:

1. **.NET SDK 10** (preview version)
   - Download from: https://dotnet.microsoft.com/download/dotnet/10.0
   - Verify installation by running: `dotnet --version`
   - You should see version `10.0.100-preview.x` or later

2. **Visual Studio 2024** (preview) or **Visual Studio Code** with C# extension
   - Optional but recommended for development

3. **Git** (optional, for version control)

## Project Structure

```
Invoicer.Web/
├── Data/               # Database context and repository
│   ├── AppDbContext.cs
│   └── InvoiceRepository.cs
├── Models/            # Domain models
│   ├── Invoice.cs
│   └── InvoiceItem.cs
├── Pages/             # Razor Pages (frontend)
│   ├── Index.cshtml
│   └── Invoices/      # Invoice pages (Index, Create, Edit, Details, Pdf)
├── Services/          # Business services
│   ├── NumberingService.cs
│   └── PdfService.cs
└── Program.cs         # Application entry point
```

## Getting Started

### Step 1: Navigate to the Project Directory

Open a terminal (PowerShell, Command Prompt, or your preferred terminal) and navigate to the project root:

```bash
cd D:\2025\Projects\Invoicer
```

### Step 2: Restore NuGet Packages

Restore all NuGet packages required by the project:

```bash
dotnet restore Invoicer.Web
```

Or if you're already in the `Invoicer.Web` directory:

```bash
dotnet restore
```

### Step 3: Build the Project

Build the project to ensure everything compiles correctly:

```bash
dotnet build Invoicer.Web
```

### Step 4: Run the Application

Run the application using the .NET CLI:

```bash
dotnet run --project Invoicer.Web
```

Or if you're in the `Invoicer.Web` directory:

```bash
dotnet run
```

The application will start and you should see output similar to:

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
```

### Step 5: Open in Browser

Open your web browser and navigate to:

- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

## Database Setup

The application uses **SQLite** database, which is automatically created when you first run the application.

### Database Location

The SQLite database file (`app.db`) is automatically created in the application's output directory:
- Debug: `Invoicer.Web\bin\Debug\net10.0\app.db`
- Release: `Invoicer.Web\bin\Release\net10.0\app.db`

### Database Initialization

The database is automatically initialized when the application starts. The `Program.cs` file contains code that ensures the database is created:

```csharp
db.Database.EnsureCreated();
```

No manual database migration is required for this simple setup.

## Features

- **Invoice Management**: Create, read, update, and view invoices
- **Invoice Items**: Add multiple items to each invoice
- **PDF Generation**: Generate PDF versions of invoices using QuestPDF
- **Auto Numbering**: Automatic invoice number generation
- **SQLite Database**: Lightweight, file-based database (no server setup required)

## Development

### Running in Development Mode

The application automatically runs in development mode when using `dotnet run`. Development mode includes:

- Detailed error pages
- Hot reload support (when enabled)
- More verbose logging

### Making Changes

1. Edit any file in the project
2. Save the file
3. If hot reload is enabled, changes will be automatically applied
4. Otherwise, stop the application (Ctrl+C) and run `dotnet run` again

### Building for Production

To build for production:

```bash
dotnet build Invoicer.Web --configuration Release
```

## Troubleshooting

### Issue: "dotnet: command not found"

**Solution**: Ensure .NET SDK 10 is installed and added to your PATH. Restart your terminal after installation.

### Issue: "Could not find a part of the path"

**Solution**: Make sure you're running the command from the correct directory. Verify the project path exists.

### Issue: Package restore fails

**Solution**: 
1. Clear NuGet cache: `dotnet nuget locals all --clear`
2. Restore packages again: `dotnet restore`

### Issue: Database errors

**Solution**: 
1. Delete the existing `app.db` file
2. Run the application again (database will be recreated)

### Issue: Port already in use

**Solution**: 
1. Stop other applications using ports 5000/5001
2. Or specify a different port: `dotnet run --urls "http://localhost:5002"`

## Project Dependencies

- **Microsoft.EntityFrameworkCore** (10.0.0-preview.7.25380.108): ORM for database operations
- **Microsoft.EntityFrameworkCore.Sqlite** (10.0.0-preview.7.25380.108): SQLite provider for EF Core
- **QuestPDF** (2024.3.0): PDF generation library

## Quick Start

If you're in a hurry, here's the fastest way to get the project running:

```bash
# Navigate to the project root
cd D:\2025\Projects\Invoicer

# Restore packages
dotnet restore Invoicer.Web

# Build the project
dotnet build Invoicer.Web

# Run the application
dotnet run --project Invoicer.Web
```

Then open your browser to `http://localhost:5000` or `https://localhost:5001`.

## Next Steps

1. **Create Invoices**: Navigate to `/Invoices` or `/Invoices/Create` to create your first invoice
2. **View Invoices**: Go to `/Invoices` to see all invoices
3. **Generate PDFs**: Use the PDF generation feature for each invoice

## Additional Notes

- The application uses UTC time for date operations
- Default currency is set to "BDT" (can be changed)
- Invoice status defaults to "Unpaid"
- The database file is stored locally in the application's bin directory

## Support

For issues or questions, refer to:
- .NET Documentation: https://learn.microsoft.com/dotnet
- ASP.NET Core Documentation: https://learn.microsoft.com/aspnet/core
- Entity Framework Core: https://learn.microsoft.com/ef/core

---

**Version**: 1.0.0  
**Built with**: .NET 10.0 Preview  
**Last Updated**: January 2025

