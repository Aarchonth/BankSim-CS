using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BankSim_CS
{
    internal class Bank
    {
        public string Bankname;
        private List<Account> Accounts = new List<Account>();
        public void AddAccount(Account account) { 
        Accounts.Add(account);
        }
        public void Transfer(Account from, Account to, int amount)
        {
            from.Withdraw(amount);
            to.deposit(amount);
        }
    }
}
