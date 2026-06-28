using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19.Models
{
        public enum CustomerType
        {
            Individual = 1,
            Business = 2
        }

        public enum AccountType
        {
            Savings = 1,
            Current = 2,
            Business = 3
        }

        public enum OwnershipType
        {
            Primary = 1,
            CoHolder = 2
        }

        public enum AccountStatus
        {
            Active = 1,
            Closed = 2
        }

        public class Branch
        {
            public string Code { get; set; } 
            public string Name { get; set; }
            public string Address { get; set; }
            public string PhoneNumber { get; set; }

            public int? ManagerId { get; set; }
            public Manager Manager { get; set; }
            public ICollection<Account> Accounts { get; set; } = new HashSet<Account>();
        }

        public class Manager
        {
            public int Id { get; set; } 
            public string FullName { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public DateTime HireDate { get; set; }

            public Branch Branch { get; set; }
        }

        public class Customer
        {
            public int Id { get; set; } 
            public string FullName { get; set; }
            public string NationalId { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public string Address { get; set; }
            public CustomerType CustomerType { get; set; }

            public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new HashSet<CustomerAccount>();
        }

        public class Account
        {
            public string AccountNumber { get; set; } 
            public decimal CurrentBalance { get; set; }
            public AccountType AccountType { get; set; }
            public DateTime OpeningDate { get; set; }

            public string BranchCode { get; set; }

            public Branch Branch { get; set; }
            public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new HashSet<CustomerAccount>();
            public ICollection<Transaction> Transactions { get; set; } = new HashSet<Transaction>();
        }

        public class CustomerAccount
        {
            public int CustomerId { get; set; }
            public Customer Customer { get; set; }

            public string AccountNumber { get; set; }
            public Account Account { get; set; }

            public DateTime OwnershipStartDate { get; set; }
            public OwnershipType OwnershipType { get; set; }
            public AccountStatus AccountStatus { get; set; }
        }

        public class Transaction
        {
            public int TransactionNumber { get; set; } 
            public DateTime TransactionDate { get; set; }
            public decimal Amount { get; set; }
            public string TransactionType { get; set; } 
            public string Note { get; set; }

            public string AccountNumber { get; set; }

            public Account Account { get; set; }
        }
    }

