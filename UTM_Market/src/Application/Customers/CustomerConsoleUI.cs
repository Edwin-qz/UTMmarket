using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Customers;

namespace UTM_Market.Application.Customers;

/// <summary>
/// Orquestador de Interfaz de Usuario para la gestión de clientes.
/// </summary>
public static class CustomerConsoleUI
{
    public static async Task ShowMenuAsync(IServiceProvider services)
    {
        bool backRequested = false;

        while (!backRequested)
        {
            Console.Clear();
            Console.WriteLine("""
                ====================================================
                           CUSTOMER MANAGEMENT MODULE
                ====================================================
                1. List all customers (Streaming)
                2. Search customer by ID
                3. Search customer by Email
                4. Advanced Search (Filters)
                5. Register new customer
                6. Update customer information
                7. Change activation status
                8. Back to main menu
                
                Select an option: 
                """);

            var option = Console.ReadLine();

            try
            {
                switch (option)
                {
                    case "1":
                        await ListAllCustomers(services.GetRequiredService<IFetchAllCustomersUseCase>());
                        break;
                    case "2":
                        await SearchCustomerById(services.GetRequiredService<IFetchCustomerByIdUseCase>());
                        break;
                    case "3":
                        await SearchCustomerByEmail(services.GetRequiredService<IFetchCustomerByEmailUseCase>());
                        break;
                    case "4":
                        await AdvancedSearch(services.GetRequiredService<ISearchCustomersUseCase>());
                        break;
                    case "5":
                        await RegisterCustomer(services.GetRequiredService<ICreateCustomerUseCase>());
                        break;
                    case "6":
                        await UpdateCustomer(
                            services.GetRequiredService<IFetchCustomerByIdUseCase>(),
                            services.GetRequiredService<IUpdateCustomerUseCase>());
                        break;
                    case "7":
                        await ChangeStatus(services.GetRequiredService<IUpdateCustomerStatusUseCase>());
                        break;
                    case "8":
                        backRequested = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again...");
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

            if (!backRequested && option != "8")
            {
                Console.WriteLine("\nPress any key to return to customer menu...");
                Console.ReadKey();
            }
        }
    }

    private static async Task ListAllCustomers(IFetchAllCustomersUseCase useCase)
    {
        Console.WriteLine("\n--- Customer List ---");
        Console.WriteLine($"{"ID",-5} | {"Full Name",-30} | {"Email",-35} | {"Status",-10}");
        Console.WriteLine(new string('-', 85));

        int count = 0;
        await foreach (var customer in useCase.ExecuteAsync())
        {
            string status = customer.IsActive ? "ACTIVE" : "INACTIVE";
            Console.WriteLine($"{customer.CustomerId,-5} | {customer.FullName,-30} | {customer.Email,-35} | {status,-10}");
            count++;
        }
        Console.WriteLine($"\nTotal customers found: {count}");
    }

    private static async Task SearchCustomerById(IFetchCustomerByIdUseCase useCase)
    {
        int id = ReadInt("\nEnter Customer ID: ");
        var customer = await useCase.ExecuteAsync(id);

        if (customer == null)
        {
            Console.WriteLine("\n[INFO] Customer not found.");
            return;
        }

        DisplayCustomerDetails(customer);
    }

    private static async Task SearchCustomerByEmail(IFetchCustomerByEmailUseCase useCase)
    {
        string email = ReadString("\nEnter Customer Email: ");
        var customer = await useCase.ExecuteAsync(email);

        if (customer == null)
        {
            Console.WriteLine("\n[INFO] Customer not found.");
            return;
        }

        DisplayCustomerDetails(customer);
    }

    private static async Task AdvancedSearch(ISearchCustomersUseCase useCase)
    {
        Console.WriteLine("\n--- Advanced Search (Leave blank to skip filter) ---");
        string? name = ReadOptionalString("Full Name contains: ");
        string? email = ReadOptionalString("Email contains: ");
        
        Console.Write("Status (1: Active, 2: Inactive, Enter: All): ");
        string statusInput = Console.ReadLine() ?? "";
        bool? isActive = statusInput switch { "1" => true, "2" => false, _ => null };

        var filter = new CustomerFilter(name, email, isActive);

        Console.WriteLine($"\n{"ID",-5} | {"Full Name",-30} | {"Email",-35} | {"Status",-10}");
        Console.WriteLine(new string('-', 85));

        await foreach (var customer in useCase.ExecuteAsync(filter))
        {
            string status = customer.IsActive ? "ACTIVE" : "INACTIVE";
            Console.WriteLine($"{customer.CustomerId,-5} | {customer.FullName,-30} | {customer.Email,-35} | {status,-10}");
        }
    }

    private static async Task RegisterCustomer(ICreateCustomerUseCase useCase)
    {
        Console.WriteLine("\n--- Register New Customer ---");
        string name = ReadString("Full Name: ");
        string email = ReadString("Email: ");

        var newCustomer = new Customer { FullName = name, Email = email };
        var registered = await useCase.ExecuteAsync(newCustomer);

        Console.WriteLine($"\n[SUCCESS] Customer registered with ID: {registered.CustomerId}");
    }

    private static async Task UpdateCustomer(IFetchCustomerByIdUseCase fetchCase, IUpdateCustomerUseCase updateCase)
    {
        int id = ReadInt("\nEnter Customer ID to update: ");
        var customer = await fetchCase.ExecuteAsync(id);

        if (customer == null)
        {
            Console.WriteLine("\n[ERROR] Customer not found.");
            return;
        }

        Console.WriteLine($"\nCurrent Info: {customer.FullName} ({customer.Email})");
        string newName = ReadOptionalString($"New Full Name (leave blank to keep '{customer.FullName}'): ") ?? customer.FullName;
        string newEmail = ReadOptionalString($"New Email (leave blank to keep '{customer.Email}'): ") ?? customer.Email;

        customer.FullName = newName;
        customer.Email = newEmail;

        bool success = await updateCase.ExecuteAsync(customer);
        if (success) Console.WriteLine("\n[SUCCESS] Customer updated successfully.");
        else Console.WriteLine("\n[ERROR] Could not update customer.");
    }

    private static async Task ChangeStatus(IUpdateCustomerStatusUseCase useCase)
    {
        int id = ReadInt("\nEnter Customer ID: ");
        Console.Write("Set status (1: Active, 0: Inactive): ");
        bool status = Console.ReadLine() == "1";

        bool success = await useCase.ExecuteAsync(id, status);
        if (success) Console.WriteLine($"\n[SUCCESS] Customer status changed to {(status ? "ACTIVE" : "INACTIVE")}.");
        else Console.WriteLine("\n[ERROR] Could not update status.");
    }

    private static void DisplayCustomerDetails(Customer c)
    {
        Console.WriteLine($"""
            
            Customer Details:
            -----------------
            ID:      {c.CustomerId}
            Name:    {c.FullName}
            Email:   {c.Email}
            Status:  {(c.IsActive ? "ACTIVE" : "INACTIVE")}
            """);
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
