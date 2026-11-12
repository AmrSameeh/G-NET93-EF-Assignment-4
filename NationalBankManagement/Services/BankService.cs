using Microsoft.EntityFrameworkCore;
using NationalBankManagement.Data;
using NationalBankManagement.Entities;
using System.Net.Mail;

namespace NationalBankManagement.Services;

public class BankService
{
    private readonly BankDbContext _context;

    public BankService(BankDbContext context)
    {
        _context = context;
    }



    public void AddCustomer()
    {
        Console.WriteLine("\n========== ADD NEW CUSTOMER ==========");

        string fullName = ReadRequiredString("Full Name: ");

        string nationalId;

        while (true)
        {
            nationalId = ReadRequiredString("National ID: ");

            if (nationalId.Length < 5 || nationalId.Length > 20)
            {
                Console.WriteLine("National ID must be between 5 and 20 characters.");
                continue;
            }

            bool exists = _context.Customers
                .Any(c => c.NationalId == nationalId);

            if (exists)
            {
                Console.WriteLine("This National ID already exists.");
                continue;
            }

            break;
        }

        DateTime dateOfBirth = ReadDate("Date of Birth (yyyy-MM-dd): ");

        string email;

        while (true)
        {
            email = ReadRequiredString("Email: ");

            try
            {
                var mail = new MailAddress(email);

                if (mail.Address != email)
                    throw new FormatException();

                break;
            }
            catch
            {
                Console.WriteLine("Invalid email format. Try again.");
            }
        }

        string phoneNumber = ReadPhone("Phone Number: ");

        string address = ReadRequiredString("Address: ");

        CustomerType customerType =
            ReadEnum<CustomerType>(
                "Customer Type (1-Individual, 2-Business): ");

        Customer customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dateOfBirth,
            Email = email,
            PhoneNumber = phoneNumber,
            Address = address,
            CustomerType = customerType
        };

        _context.Customers.Add(customer);

        try
        {
            _context.SaveChanges();

            Console.WriteLine("\nCustomer added successfully!");
            Console.WriteLine($"Customer ID: {customer.Id}");
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("Unable to add customer. Please check the entered data.");
        }
    }


    public void OpenAccount()
    {
        Console.WriteLine("\n========== OPEN NEW ACCOUNT ==========");

        string accountNumber =
            ReadRequiredString("Account Number: ");

        if (_context.Accounts.Any(a => a.AccountNumber == accountNumber))
        {
            Console.WriteLine("Account number already exists.");
            return;
        }

        AccountType accountType =
            ReadEnum<AccountType>(
                "Account Type (1-Savings, 2-Current): ");

        string branchCode =
            ReadRequiredString("Branch Code: ");

        Branch? branch = _context.Branches
            .FirstOrDefault(b => b.Code == branchCode);

        if (branch == null)
        {
            Console.WriteLine("Branch does not exist.");
            return;
        }

        int customerId = ReadPositiveInt("Customer ID: ");

        Customer? customer = _context.Customers
            .FirstOrDefault(c => c.Id == customerId);

        if (customer == null)
        {
            Console.WriteLine("Customer does not exist.");
            return;
        }

        OwnershipType ownershipType =
            ReadEnum<OwnershipType>(
                "Ownership Role (1-Primary, 2-CoHolder): ");


        Account account = new Account
        {
            AccountNumber = accountNumber,
            AccountType = accountType,
            CurrentBalance = 0,
            OpeningDate = DateTime.Now,
            BranchCode = branchCode
        };

        // Create CustomerAccount

        CustomerAccount customerAccount = new CustomerAccount
        {
            CustomerId = customerId,
            AccountNumber = accountNumber,
            OwnershipStartDate = DateTime.Now,
            OwnershipType = ownershipType,
            AccountStatus = AccountStatus.Active
        };

        _context.Accounts.Add(account);

        _context.CustomerAccounts.Add(customerAccount);

        try
        {
            _context.SaveChanges();

            Console.WriteLine("\nAccount opened successfully!");
            Console.WriteLine($"Account Number: {accountNumber}");
            Console.WriteLine($"Customer: {customer.FullName}");
            Console.WriteLine($"Branch: {branch.Name}");
            Console.WriteLine($"Ownership: {ownershipType}");
            Console.WriteLine("Initial Balance: 0.00");
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("Failed to open account. Please check the data.");
        }
    }


    public void UpdateAccountStatus()
    {
        Console.WriteLine("\n========== UPDATE ACCOUNT STATUS ==========");

        string accountNumber =
            ReadRequiredString("Account Number: ");

        int customerId =
            ReadPositiveInt("Customer ID: ");

        CustomerAccount? customerAccount =
            _context.CustomerAccounts
                .FirstOrDefault(ca =>
                    ca.AccountNumber == accountNumber &&
                    ca.CustomerId == customerId);

        if (customerAccount == null)
        {
            Console.WriteLine(
                "Account or customer association does not exist.");

            return;
        }


        customerAccount.AccountStatus =
            customerAccount.AccountStatus == AccountStatus.Active
                ? AccountStatus.Inactive
                : AccountStatus.Active;

        try
        {
            _context.SaveChanges();

            Console.WriteLine("\nAccount status updated successfully!");
            Console.WriteLine(
                $"New Status: {customerAccount.AccountStatus}");
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("Failed to update account status.");
        }
    }


    public void RemoveAccount()
    {
        Console.WriteLine("\n========== REMOVE ACCOUNT ==========");

        string accountNumber =
            ReadRequiredString("Account Number: ");

        int customerId =
            ReadPositiveInt("Customer ID: ");

        CustomerAccount? customerAccount =
            _context.CustomerAccounts
                .FirstOrDefault(ca =>
                    ca.AccountNumber == accountNumber &&
                    ca.CustomerId == customerId);

        if (customerAccount == null)
        {
            Console.WriteLine(
                "This customer is not associated with this account.");

            return;
        }

        _context.CustomerAccounts.Remove(customerAccount);

        try
        {
            _context.SaveChanges();

            Console.WriteLine(
                "\nCustomer removed from account successfully!");

            Console.WriteLine(
                "The account itself was not deleted.");
        }
        catch (DbUpdateException)
        {
            Console.WriteLine("Failed to remove customer from account.");
        }
    }

    // =====================================
    // 5. List Customers With Accounts
    // =====================================

    public void ListCustomers()
    {
        Console.WriteLine("\n========== CUSTOMERS LIST ==========");

        var customers = _context.Customers

            .Include(c => c.CustomerAccounts)

                .ThenInclude(ca => ca.Account)

                    .ThenInclude(a => a.Branch)

            .AsNoTracking()

            .ToList();

        if (!customers.Any())
        {
            Console.WriteLine("No customers found.");
            return;
        }

        foreach (var customer in customers)
        {
            Console.WriteLine("\n----------------------------------------");

            Console.WriteLine($"Customer ID: {customer.Id}");
            Console.WriteLine($"Full Name: {customer.FullName}");
            Console.WriteLine($"National ID: {customer.NationalId}");
            Console.WriteLine($"Email: {customer.Email}");
            Console.WriteLine($"Phone: {customer.PhoneNumber}");
            Console.WriteLine($"Address: {customer.Address}");
            Console.WriteLine($"Date of Birth: {customer.DateOfBirth:yyyy-MM-dd}");
            Console.WriteLine($"Customer Type: {customer.CustomerType}");

            Console.WriteLine("\nAccounts:");

            if (!customer.CustomerAccounts.Any())
            {
                Console.WriteLine("No accounts found.");
                continue;
            }

            foreach (var customerAccount in customer.CustomerAccounts)
            {
                Account account = customerAccount.Account;

                Console.WriteLine("  --------------------------");

                Console.WriteLine(
                    $"  Account Number: {account.AccountNumber}");

                Console.WriteLine(
                    $"  Account Type: {account.AccountType}");

                Console.WriteLine(
                    $"  Balance: {account.CurrentBalance:F2}");

                Console.WriteLine(
                    $"  Opening Date: {account.OpeningDate:yyyy-MM-dd}");

                Console.WriteLine(
                    $"  Branch: {account.Branch.Name}");

                Console.WriteLine(
                    $"  Ownership: {customerAccount.OwnershipType}");

                Console.WriteLine(
                    $"  Status: {customerAccount.AccountStatus}");

                Console.WriteLine(
                    $"  Ownership Start Date: {customerAccount.OwnershipStartDate:yyyy-MM-dd}");
            }
        }

        Console.WriteLine("\n----------------------------------------");
    }

    // =====================================
    // Input Validation Helpers
    // =====================================

    private static string ReadRequiredString(string message)
    {
        while (true)
        {
            Console.Write(message);

            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("Input cannot be empty. Try again.");
        }
    }

    private static int ReadPositiveInt(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out int value)
                && value > 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a valid positive number.");
        }
    }

    private static DateTime ReadDate(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (DateTime.TryParse(Console.ReadLine(), out DateTime date)
                && date < DateTime.Today)
            {
                return date;
            }

            Console.WriteLine(
                "Please enter a valid date in the past.");
        }
    }

    private static string ReadPhone(string message)
    {
        while (true)
        {
            string phone = ReadRequiredString(message);

            if (phone.Length >= 7 &&
                phone.Length <= 15 &&
                phone.All(char.IsDigit))
            {
                return phone;
            }

            Console.WriteLine(
                "Phone number must contain 7-15 digits.");
        }
    }

    private static T ReadEnum<T>(string message)
        where T : struct, Enum
    {
        while (true)
        {
            Console.Write(message);

            string? input = Console.ReadLine();

            if (Enum.TryParse<T>(input, true, out T result)
                && Enum.IsDefined(typeof(T), result))
            {
                return result;
            }

            Console.WriteLine(
                "Invalid choice. Please enter a valid option.");
        }
    }
}