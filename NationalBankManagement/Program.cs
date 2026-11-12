using Microsoft.EntityFrameworkCore;
using NationalBankManagement.Data;
using NationalBankManagement.Services;

namespace NationalBankManagement;

internal class Program
{
    static void Main(string[] args)
    {
        // Apply pending migrations

        try
        {
            using (var context = new BankDbContext())
            {
                context.Database.Migrate();
            }

            Console.WriteLine(
                "Database connected successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Database connection failed!");
            Console.WriteLine(ex.Message);
            return;
        }

        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("======================================");
            Console.WriteLine("       NATIONAL BANK MANAGEMENT       ");
            Console.WriteLine("======================================");

            Console.WriteLine("1. Add New Customer");
            Console.WriteLine("2. Open New Account");
            Console.WriteLine("3. Update Account Status");
            Console.WriteLine("4. Remove Account From Customer");
            Console.WriteLine("5. List All Customers With Accounts");
            Console.WriteLine("0. Exit");

            Console.WriteLine("======================================");

            Console.Write("Enter your choice: ");

            string? choice = Console.ReadLine();

            if (!int.TryParse(choice, out int option))
            {
                Console.WriteLine(
                    "\nInvalid input! Please enter a number.");

                Pause();
                continue;
            }

            if (option == 0)
            {
                running = false;
                continue;
            }

            try
            {
                using var context = new BankDbContext();

                var service = new BankService(context);

                switch (option)
                {
                    case 1:
                        service.AddCustomer();
                        break;

                    case 2:
                        service.OpenAccount();
                        break;

                    case 3:
                        service.UpdateAccountStatus();
                        break;

                    case 4:
                        service.RemoveAccount();
                        break;

                    case 5:
                        service.ListCustomers();
                        break;

                    default:
                        Console.WriteLine(
                            "\nInvalid option! Choose from 0 to 5.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"\nAn unexpected error occurred: {ex.Message}");
            }

            Pause();
        }

        Console.WriteLine("\nThank you for using National Bank Management!");
    }

    static void Pause()
    {
        Console.WriteLine(
            "\nPress any key to return to the menu...");

        Console.ReadKey(true);
    }
}