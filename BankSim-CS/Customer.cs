using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSim_CS
{
    internal class Customer
    {
        
        public string Name { get; set; }
        public string CustomerID { get; set; }

        public List<Account> CustomerAccounts = new List<Account> ();

        public void OpenAccount(Bank bank, Customer customer)
        {
            Account account = new Account { 
            AccountNumber = "0A",
            Balance = 0,
            Owner = customer
            };
            CustomerAccounts.Add(account);
            bank.AddAccount(account);
        }
    }
}
