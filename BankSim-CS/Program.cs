using BankSim_CS;

class Program
{
   /* static void Program()
    {
        Bank bank = new Bank(); 
    }*/
    static void Main()
    {
        
        Bank bank = new Bank();
        Customer Aaron = new Customer { Name = "Aaron", CustomerID = "C001" };
        Customer Lukas = new Customer { Name = "Lukas", CustomerID = "C002" };
        Account account1 = Aaron.OpenAccount(bank, Aaron);
        Account account2 = Lukas.OpenAccount(bank, Lukas);

        bank.Transfer(account1, account2, 200);
        Aaron.showBalance(account1);
        Lukas.showBalance(account2);
        
        

    }
}