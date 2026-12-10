# Document Processor

A console application that imports product data from files (CSV, DOCX) into a SQLite
database and exports it back to CSV, PDF, or DOCX.

## Requirements

- .NET 10 SDK
- Windows (uses WinForms file dialogs)

## Setup

1. Clone the repository.
2. Create `appsettings.json` in the project root (next to `.csproj`):

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Data Source=path\\to\\your\\products.db"
     }
   }
   ```

   The database is created on first run if it does not exist.

3. Restore packages:

   ```bash
   dotnet restore
   ```

## Running

```bash
dotnet run
```

The app presents a menu:

| Option | Action |
|--------|--------|
| `0`    | Import – pick a `.csv` or `.docx` file, data is written to the database |
| `1`    | Export – pick a target `.csv`, `.pdf`, or `.docx` file, data is read from the database |
| `2`    | Exit |

On startup, an empty database is seeded from `products.csv` and the products are
shown in the console. Imports add records with new IDs and skip existing IDs.

## Architecture Choices

- **DTO for file I/O.** The file format is flat (`CategoryName` as a string), while
  the database is normalised (`CategoryId` as a foreign key). A dedicated DTO
  (`GetProductDTO`) bridges the two, so import and export are symmetric — the same
  file you export can be re-imported without data loss.
- **Processors know nothing about entities.** Each processor (`CsvProcessor`,
  `DocxProcessor`, `PdfProcessor`) takes a file path, opens its own `DbContext`,
  and does its job. `Program.cs` only routes by file extension.
- **`appsettings.json` for the connection string.** The database path is externalised
  so the project can be pointed at any SQLite file without recompilation.
- **QuestPDF (Community license)** for PDF generation — it produces a clean table
  with a header row and is the most straightforward .NET PDF library.
