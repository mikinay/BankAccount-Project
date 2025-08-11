using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccount
{
    internal class AccountNumber
    {
        public int accountno = 10;
        public int Accountno
        { get { return accountno; } set { accountno = value; } }
        public AccountNumber()
        {
            Accountno = accountno;
            accountno++;

        }
    }
}
