using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Sales;
using UTM_Market.Core.UseCases.Products;

namespace UTM_Market.Application.Sales;

/// <summary>
/// Orquestador de Interfaz de Usuario para la gestión de ventas.
/// </summary>
public static class SaleConsoleUI
{
    public static async Task ShowMenuAsync(IServiceProvider services)
    {
        bool backRequested = false;

        while (!backRequested)
        {
            Console.Clear();
            Console.WriteLine("""
                ====================================================
                             SALES MANAGEMENT MODULE
                ====================================================
                1. List all sales (Streaming)
                2. Search sale by ID
                3. Search sales by filter (Folio/Status)
                4. Register new sale
                5. Update sale status (Complete/Cancel)
                6. Back to main menu
                
                Select an option: 
                """);

            var option = Console.ReadLine();

            try
            {
                switch (option)
                {
                    case "1":
                        await ListAllSales(services.GetRequiredService<IFetchAllSalesUseCase>());
                        break;
                    case "2":
                        await SearchSaleById(services.GetRequiredService<IFetchSaleByIdUseCase>());
                        break;
                    case "3":
                        await SearchSalesByFilter(services.GetRequiredService<IFetchSalesByFilterUseCase>());
                        break;
                    case "4":
                        await CreateNewSale(
                            services.GetRequiredService<ICreateSaleUseCase>(),
                            services.GetRequiredService<IGetProductByIdUseCase>());
                        break;
                    case "5":
                        await UpdateStatus(services.GetRequiredService<IUpdateSaleStatusUseCase>());
                        break;
                    case "6":
                        backRequested = true;
                        break;
                    default:
                        Console.WriteLine("\nInvalid option. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[ERROR] {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }

            if (!backRequested && option != "6")
            {
                Console.WriteLine("\nPress any key to return to sales menu...");
                Console.ReadKey();
            }
        }
    }

    private static async Task ListAllSales(IFetchAllSalesUseCase useCase)
    {
        Console.WriteLine("\n--- Sales History ---");
        Console.WriteLine($"{"ID",-5} | {"Folio",-15} | {"Date",-20} | {"Status",-12} | {"Total",-10}");
        Console.WriteLine(new string('-', 75));

        int count = 0;
        await foreach (var sale in useCase.ExecuteAsync())
        {
            Console.WriteLine($"{sale.SaleID,-5} | {sale.Folio,-15} | {sale.SaleDate,-20:g} | {sale.Status,-12} | {sale.TotalSale,10:C}");
            count++;
        }
        Console.WriteLine($"\nTotal sales records: {count}");
    }

    private static async Task SearchSaleById(IFetchSaleByIdUseCase useCase)
    {
        int id = ReadInt("\nEnter Sale ID: ");
        var sale = await useCase.ExecuteAsync(id);

        if (sale == null)
        {
            Console.WriteLine("\n[INFO] Sale not found.");
            return;
        }

        DisplaySaleDetails(sale);
    }

    private static async Task SearchSalesByFilter(IFetchSalesByFilterUseCase useCase)
    {
        Console.WriteLine("\n--- Search Sales by Filter ---");
        string? folio = ReadOptionalString("Folio contains: ");
        
        Console.WriteLine("\nSelect Status (1: Pending, 2: Completed, 3: Cancelled, Enter: All): ");
        string statusInput = Console.ReadLine() ?? "";
        SaleStatus? status = statusInput switch { "1" => SaleStatus.Pending, "2" => SaleStatus.Completed, "3" => SaleStatus.Cancelled, _ => null };

        var filter = new SaleFilter
        {
            Folio = folio,
            Status = status
        };

        Console.WriteLine($"\n{"ID",-5} | {"Folio",-15} | {"Date",-20} | {"Status",-12} | {"Total",-10}");
        Console.WriteLine(new string('-', 75));

        await foreach (var sale in useCase.ExecuteAsync(filter))
        {
            Console.WriteLine($"{sale.SaleID,-5} | {sale.Folio,-15} | {sale.SaleDate,-20:g} | {sale.Status,-12} | {sale.TotalSale,10:C}");
        }
    }

    private static async Task CreateNewSale(ICreateSaleUseCase saleUseCase, IGetProductByIdUseCase productUseCase)
    {
        Console.WriteLine("\n--- New Sale Registration ---");
        string folio = "SL-" + DateTime.Now.Ticks.ToString().Substring(10);
        var sale = new Sale(0, folio);

        bool addingItems = true;
        while (addingItems)
        {
            int productId = ReadInt("Enter Product ID to add: ");
            var product = await productUseCase.ExecuteAsync(productId);

            if (product == null)
            {
                Console.WriteLine("[ERROR] Product not found.");
            }
            else
            {
                int qty = ReadInt($"Quantity for '{product.Name}' (Stock: {product.Stock}): ");
                if (qty > product.Stock)
                {
                    Console.WriteLine("[WARNING] Insufficient stock. Proceed anyway? (y/n)");
                    if (Console.ReadLine()?.ToLower() != "y") continue;
                }
                
                sale.AddDetail(product, qty);
                Console.WriteLine($"[ADDED] {product.Name} x {qty}");
            }

            Console.Write("\nAdd another item? (y/n): ");
            addingItems = Console.ReadLine()?.ToLower() == "y";
        }

        if (sale.Details.Count == 0)
        {
            Console.WriteLine("\n[CANCELLED] No items added to sale.");
            return;
        }

        Console.WriteLine($"\nTotal Sale: {sale.TotalSale:C}");
        Console.Write("Confirm Sale? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            var registeredSale = await saleUseCase.ExecuteAsync(sale);
            Console.WriteLine($"\n[SUCCESS] Sale registered successfully with ID: {registeredSale.SaleID}");
        }
    }

    private static async Task UpdateStatus(IUpdateSaleStatusUseCase useCase)
    {
        int id = ReadInt("\nEnter Sale ID: ");
        Console.WriteLine("Select New Status (2: Completed, 3: Cancelled): ");
        string opt = Console.ReadLine() ?? "";
        SaleStatus newStatus = opt == "2" ? SaleStatus.Completed : SaleStatus.Cancelled;

        bool success = await useCase.ExecuteAsync(id, newStatus);
        if (success) Console.WriteLine($"\n[SUCCESS] Sale status updated to {newStatus}.");
        else Console.WriteLine("\n[ERROR] Could not update sale status.");
    }

    private static void DisplaySaleDetails(Sale s)
    {
        Console.WriteLine($"""
            
            Sale Summary:
            ----------------------------------------------------
            ID:      {s.SaleID}
            Folio:   {s.Folio}
            Date:    {s.SaleDate:g}
            Status:  {s.Status}
            Total:   {s.TotalSale:C}
            
            Details:
            """);
        
        foreach (var d in s.Details)
        {
            Console.WriteLine($" - {d.Product.Name} ({d.Quantity} units @ {d.UnitPrice:C}) = {d.TotalDetail:C}");
        }
    }

    // --- Helpers ---

    private static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? val = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(val)) return val.Trim();
            Console.WriteLine("Input cannot be empty.");
        }
    }

    private static string? ReadOptionalString(string prompt)
    {
        Console.Write(prompt);
        string? val = Console.ReadLine();
        return string.IsNullOrWhiteSpace(val) ? null : val.Trim();
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int val)) return val;
            Console.WriteLine("Invalid number. Please enter an integer.");
        }
    }
}
