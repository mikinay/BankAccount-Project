using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    internal class BankAccount
    {
        public List<Transaction> transactions = new List<Transaction>();

        private decimal accountbalance;

        public decimal Accountbalance { get { return accountbalance; } set { accountbalance = value; } }


        public BankAccount(decimal initialdepositvalue)
        {
            if (initialdepositvalue <= 0)
            { throw new ArgumentException("initialdepositvalue can not be 0 and less"); }
            this.Accountbalance += initialdepositvalue;
            transactions.Add(new Transaction(initialdepositvalue, DateTime.Now, "Initial Value"));
        }
        public void CurrentAmount()
        { Console.WriteLine($"Your Balance is now {Accountbalance}"); }
        public string Deposit(decimal depositamount)
        {
            if (depositamount > 0)
            {
                Accountbalance += depositamount;
                transactions.Add(new Transaction(depositamount, DateTime.Now, "Deposit"));
                return "Deposit successful";
            }
            else if (depositamount < 0)
            { return "Error: Deposit amount must be positive"; }
            else
            { return "Error: Deposit amount must be greater than 0"; }

        }
        public string WithDrawal(decimal withdrawalammount)
        {
            if (Accountbalance >= withdrawalammount)
            {
                Accountbalance -= withdrawalammount;
                transactions.Add(new Transaction(withdrawalammount, DateTime.Now, "Withdraw"));
                return "Withdrawal successful";

            }

            else if (withdrawalammount < 0)
            { return "Error: Withdrawal amount must be positive"; }
            else if (withdrawalammount == 0)
            { return "Error: Withdrawal amount must be greater than 0"; }
            else
            { return "Error: Insufficient funds available"; }

        }
        public void TransactionInfo()
        {
            foreach (Transaction transaction in transactions)
            {
                Console.WriteLine(transaction);
            }
        }
        public decimal AccountAmount
        {
            get 
            { 
            
            return  Math.Round(Accountbalance, 2); 
            }
        }

    }

        }
        
        
    

    

