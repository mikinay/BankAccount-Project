namespace BankAccount
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount x = new BankAccount(100);
            Console.WriteLine(x.Deposit(50));
            x.CurrentAmount();
;          
           
        }
    }
}
