namespace Document.Processor;

using Microsoft.EntityFrameworkCore;

public partial class Program
{
    [STAThread]
    static void Main()
    {
        using (var context = new AppDbContext())
        {
            context.Database.EnsureCreated();
            if (!context.Products.Any())
                new CsvProcessor().Import(Path.Combine(AppContext.BaseDirectory, "products.csv"));
        }

        ShowProducts();
        Console.WriteLine("Choose option");
        Console.WriteLine("0 - import\n1 - export\n2 - exit");

        while (true)
        {
            var choice = Console.ReadLine();
            try
            {
                if (choice == "0")
                {
                    using var dialog = new OpenFileDialog
                    {
                        Filter = "(*.csv)|*.csv|(*.docx)|*.docx"
                    };

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        var filePath = dialog.FileName;
                        var exporter = GetImporter(Path.GetExtension(filePath));
                        exporter.Import(filePath);
                        Console.WriteLine("Import completed");
                        ShowProducts();
                    }
                }

                else if (choice == "1")
                {
                    using var dialog = new SaveFileDialog
                    {
                        Filter = "(*.pdf)|*.pdf|(*.csv)|*.csv|(*.docx)|*.docx",
                        DefaultExt = "csv",
                        FileName = "export"
                    };

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        var filePath = dialog.FileName;
                        var exporter = GetExporter(Path.GetExtension(filePath));
                        exporter.Export(filePath);
                        Console.WriteLine("Export completed");
                    }
                }

                else if (choice == "2")
                    break;

                else
                    Console.WriteLine("Invalid operation");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }         
        }   
    }

    private static void ShowProducts()
    {
        using var context = new AppDbContext();
        var products = context.Products.Include(p => p.Category).ToList();

        Console.WriteLine("Id | Name | Price | Category | Quantity");
        foreach (var product in products)
            Console.WriteLine($"{product.Id} | {product.Name} | {product.Price} | {product.Category?.Name} | {product.Quantity}");
    }

    private static IExporter GetExporter(string extension)
    {
        switch (extension)
        {
            case ".csv": return new CsvProcessor();
            case ".pdf": return new PdfProcessor();
            case ".docx": return new DocxProcessor();
            default: break;
        }
        throw new NotSupportedException("Unsupported file format");
    }

    private static IImporter GetImporter(string extension) 
    {
        switch (extension)
        {
            case ".csv": return new CsvProcessor();
            case ".docx": return new DocxProcessor();
            default: break;
        }
        throw new NotSupportedException("Unsupported file format");
    }
}
