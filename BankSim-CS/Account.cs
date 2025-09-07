using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSim_CS
{
    internal class Account
    {
        public string AccountNumber;
        public int Balance {  get; set; } 
        public Customer Owner;

        public void Withdraw(int ammount)
        {
            Balance -= ammount;
        }
        public void deposit(int ammount) 
        { 
            Balance += ammount;
        }
        
    }
}
