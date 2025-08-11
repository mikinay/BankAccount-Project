using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    internal class Transaction
    {
        public decimal Amount { get; set; }
        public DateTime Date { get;set; }
        public string TransactionType { get; set; }
        public Transaction(decimal Amount,DateTime Date,string TransactionType) 
        {
            this.Amount = Amount; 
            this.Date = Date;
            this.TransactionType = TransactionType;
        }
        public override string ToString()
        {
            return $"{Amount } on the date of {Date} type {TransactionType}";
        }
    }
}
