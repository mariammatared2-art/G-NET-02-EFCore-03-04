using System.Security.Principal;
using ConsoleApp19.Data;
using ConsoleApp19.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Assignment
            //    using (var context = new BankDbContext())
            //    {
            //        context.Database.EnsureCreated();
            //    }

            //    bool running = true;
            //    while (running)
            //    {
            //        Console.Clear();
            //        Console.WriteLine("National Bank Management"); 
            //        Console.WriteLine("===================================");
            //        Console.WriteLine("1) Add a new Customer");
            //        Console.WriteLine("2) Open a new Account for a Customer");
            //        Console.WriteLine("3) Update Account Status (Active / Closed)");
            //        Console.WriteLine("4) Remove an Account from a Customer");
            //        Console.WriteLine("5) List all Customers (with accounts)");
            //        Console.WriteLine("0) Exit");
            //        Console.Write("Enter choice: ");

            //        string choice = Console.ReadLine();
            //        switch (choice)
            //        {
            //            case "1":
            //                AddCustomer(name);
            //                break;
            //            case "2":
            //                OpenAccount();
            //                break;
            //            case "3":
            //                UpdateAccountStatus();
            //                break;
            //            case "4":
            //                RemoveAccountFromCustomer();
            //                break;
            //            case "5":
            //                ListAllCustomers();
            //                break;
            //            case "0":
            //                running = false;
            //                Console.WriteLine("Exiting application. Goodbye!");
            //                break;
            //            default:
            //                Console.WriteLine("Invalid selection. Please choose a valid menu option.");
            //                PauseAndReturn();
            //                break;
            //        }
            //    }
            //}

            //private static void AddCustomer(object name) => throw new NotImplementedException();

            //static void AddCustomer(string? name)
            //{
            //    Console.Clear();
            //    Console.WriteLine("Add New Customer");
            //    Console.WriteLine("----------------");

            //    Console.Write("Full Name: ");
            //    string? v = Console.ReadLine();

            //    Console.Write("National ID: ");
            //    string nationalId = Console.ReadLine();

            //    DateTime dob;
            //    while (true)
            //    {
            //        Console.Write("Date of Birth (yyyy-MM-dd): ");
            //        if (DateTime.TryParse(Console.ReadLine(), out dob)) break;
            //        Console.WriteLine("Invalid date format. Please look at the template formatting sample.");
            //    }

            //    Console.Write("Email: ");
            //    string email = Console.ReadLine();

            //    Console.Write("Phone: ");
            //    string phone = Console.ReadLine();

            //    Console.Write("Address: ");
            //    string address = Console.ReadLine();

            //    Console.WriteLine("Customer Type:");
            //    Console.WriteLine("1) Individual");
            //    Console.WriteLine("2) Business");
            //    Console.Write("Choice: ");

            //    CustomerType type = CustomerType.Individual;
            //    bool validChoice = false;
            //    while (!validChoice)
            //    {
            //        string typeChoice = Console.ReadLine();
            //        if (typeChoice == "1") { type = CustomerType.Individual; validChoice = true; }
            //        else if (typeChoice == "2") { type = CustomerType.Business; validChoice = true; }
            //        else { Console.Write("Invalid choice. Enter 1 or 2: "); }
            //    }

            //    using (var context = new BankDbContext())
            //    {
            //        var customer = new Customer
            //        {
            //            FullName = v,
            //            NationalId = nationalId,
            //            DateOfBirth = dob,
            //            Email = email,
            //            PhoneNumber = phone,
            //            Address = address,
            //            CustomerType = type
            //        };

            //        context.Customers.Add(customer);
            //        context.SaveChanges();
            //        Console.WriteLine($"\nCustomer created successfully. CustomerId = {customer.Id}");
            //    }
            //    PauseAndReturn();
            //}

            //static void OpenAccount()
            //{
            //    Console.Clear();
            //    Console.WriteLine("Open New Account");
            //    Console.WriteLine("----------------");

            //    Console.Write("Account Number: ");
            //    string accNum = Console.ReadLine();

            //    Console.WriteLine("Account Type:");
            //    Console.WriteLine("1) Savings");
            //    Console.WriteLine("2) Current");
            //    Console.WriteLine("3) Business");
            //    Console.Write("Choice: ");

            //    AccountType accType = AccountType.Savings;
            //    bool validAccChoice = false;
            //    while (!validAccChoice)
            //    {
            //        string choice = Console.ReadLine();
            //        if (choice == "1") { accType = AccountType.Savings; validAccChoice = true; }
            //        else if (choice == "2") { accType = AccountType.Current; validAccChoice = true; }
            //        else if (choice == "3") { accType = AccountType.Business; validAccChoice = true; }
            //        else { Console.Write("Invalid choice. Choose 1, 2, or 3: "); }
            //    }

            //    Console.Write("Branch Code: ");
            //    string branchCode = Console.ReadLine();

            //    int custId;
            //    while (true)
            //    {
            //        Console.Write("Customer Id: ");
            //        if (int.TryParse(Console.ReadLine(), out custId)) break;
            //        Console.WriteLine("Invalid numeric value.");
            //    }

            //    Console.WriteLine("Ownership Role:");
            //    Console.WriteLine("1) Primary");
            //    Console.WriteLine("2) CoHolder");
            //    Console.Write("Choice: ");

            //    OwnershipType ownerRole = OwnershipType.Primary;
            //    bool validRoleChoice = false;
            //    while (!validRoleChoice)
            //    {
            //        string choice = Console.ReadLine();
            //        if (choice == "1") { ownerRole = OwnershipType.Primary; validRoleChoice = true; }
            //        else if (choice == "2") { ownerRole = OwnershipType.CoHolder; validRoleChoice = true; }
            //        else { Console.Write("Invalid choice. Choose 1 or 2: "); }
            //    }

            //    Console.WriteLine($"\nValidating branch '{branchCode}' and customer #{custId}...");

            //    using (var context = new BankDbContext())
            //    {
            //        var branchExists = context.Branches.Any(b => b.Code == branchCode);
            //        var customer = context.Customers.Find(custId);

            //        if (!branchExists)
            //        {
            //            Console.WriteLine("Error: Specified Branch Code does not exist.");
            //            PauseAndReturn();
            //            return;
            //        }
            //        if (customer == null)
            //        {
            //            Console.WriteLine("Error: Specified Customer ID does not exist.");
            //            PauseAndReturn();
            //            return;
            //        }

            //        var account = context.Accounts.Find(accNum);
            //        if (account == null)
            //        {
            //            account = new Account
            //            {
            //                AccountNumber = accNum,
            //                AccountType = accType,
            //                BranchCode = branchCode,
            //                OpeningDate = DateTime.Now,
            //                CurrentBalance = 0.00m 
            //            };
            //            context.Accounts.Add(account);
            //        }

            //        var customerAccount = new CustomerAccount
            //        {
            //            CustomerId = custId,
            //            AccountNumber = accNum,
            //            OwnershipStartDate = DateTime.Now,
            //            OwnershipType = ownerRole,
            //            AccountStatus = AccountStatus.Active
            //        };

            //        context.CustomerAccounts.Add(customerAccount);
            //        context.SaveChanges();

            //        Console.WriteLine($"Account '{accNum}' created and linked to customer {custId} as {ownerRole} owner.");
            //    }
            //    PauseAndReturn();
            //}

            //static void UpdateAccountStatus()
            //{
            //    Console.Clear();
            //    Console.WriteLine("Update Account Status");
            //    Console.WriteLine("---------------------");

            //    Console.Write("Account Number: ");
            //    string accNum = Console.ReadLine();

            //    int custId;
            //    while (true)
            //    {
            //        Console.Write("Customer Id: ");
            //        if (int.TryParse(Console.ReadLine(), out custId)) break;
            //        Console.WriteLine("Invalid input. Enter a proper ID.");
            //    }

            //    Console.WriteLine("New Status:");
            //    Console.WriteLine("1) Active");
            //    Console.WriteLine("2) Closed");
            //    Console.Write("Choice: ");

            //    AccountStatus status = AccountStatus.Active;
            //    bool validChoice = false;
            //    while (!validChoice)
            //    {
            //        string choice = Console.ReadLine();
            //        if (choice == "1") { status = AccountStatus.Active; validChoice = true; }
            //        else if (choice == "2") { status = AccountStatus.Closed; validChoice = true; }
            //        else { Console.Write("Invalid choice. Choose 1 or 2: "); }
            //    }

            //    using (var context = new BankDbContext())
            //    {
            //        var targetRelation = context.CustomerAccounts
            //            .FirstOrDefault(ca => ca.AccountNumber == accNum && ca.CustomerId == custId);

            //        if (targetRelation == null)
            //        {
            //            Console.WriteLine("Error: Relationship mapping records not found.");
            //        }
            //        else
            //        {
            //            targetRelation.AccountStatus = status;
            //            context.SaveChanges();
            //            Console.WriteLine($"Status updated to {status}.");
            //        }
            //    }
            //    PauseAndReturn();
            //}

            //static void RemoveAccountFromCustomer()
            //{
            //    Console.Clear();
            //    Console.WriteLine("Remove Account From Customer");
            //    Console.WriteLine("----------------------------");

            //    Console.Write("Account Number: ");
            //    string accNum = Console.ReadLine();

            //    int custId;
            //    while (true)
            //    {
            //        Console.Write("Customer Id: ");
            //        if (int.TryParse(Console.ReadLine(), out custId)) break;
            //        Console.WriteLine("Invalid ID parsing input entries.");
            //    }

            //    using (var context = new BankDbContext())
            //    {
            //        var targetRelation = context.CustomerAccounts
            //            .FirstOrDefault(ca => ca.AccountNumber == accNum && ca.CustomerId == custId);

            //        if (targetRelation == null)
            //        {
            //            Console.WriteLine("Error: Record connection link not found.");
            //            PauseAndReturn();
            //            return;
            //        }

            //        context.CustomerAccounts.Remove(targetRelation);
            //        context.SaveChanges();
            //        Console.WriteLine("Ownership link deleted.");

            //        bool otherOwnersExist = context.CustomerAccounts.Any(ca => ca.AccountNumber == accNum);
            //        if (!otherOwnersExist)
            //        {
            //            var account = context.Accounts.Find(accNum);
            //            if (account != null)
            //            {
            //                context.Accounts.Remove(account);
            //                context.SaveChanges();
            //                Console.WriteLine($"That was the last owner; account '{accNum}' was also removed.");
            //            }
            //        }
            //    }
            //    PauseAndReturn();
            //}

            //static void ListAllCustomers()
            //{
            //    Console.Clear();
            //    Console.WriteLine("---All Customers");
            //    Console.WriteLine("----------------");

            //    using (var context = new BankDbContext())
            //    {
            //        var customers = context.Customers
            //            .Include(c => c.CustomerAccounts)
            //                .ThenInclude(ca => ca.Account)
            //                    .ThenInclude(a => a.Branch)
            //            .ToList();

            //        foreach (var cust in customers)
            //        {
            //            Console.WriteLine($"#{cust.Id} {cust.FullName} ({cust.CustomerType})");
            //            if (!cust.CustomerAccounts.Any())
            //            {
            //                Console.WriteLine(" (no accounts)");
            //            }
            //            else
            //            {
            //                foreach (var ca in cust.CustomerAccounts)
            //                {
            //                    var acc = ca.Account;
            //                    string branchNameStr = acc.Branch != null ? $"@{acc.Branch.Name}" : "";
            //                    Console.WriteLine($"  {acc.AccountNumber}-{acc.AccountType.ToString().Substring(0, 3).ToUpper()} {acc.AccountType} Balance: {acc.CurrentBalance:N2} {ca.OwnershipType} {ca.AccountStatus} {branchNameStr}");
            //                }
            //            }
            //        }
            //    }
            //    PauseAndReturn();
            //}

            //static void PauseAndReturn()
            //{
            //    Console.WriteLine("\nPress any key to return to the menu...");
            //    Console.ReadKey();
            //}
            #endregion
        }
    }
}
        
    

