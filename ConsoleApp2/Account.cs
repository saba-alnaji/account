using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2
{
    internal class Account
    {
        #region Design Prop
        public int Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public DateOnly DOB { get; set; }
        public double Balance { get; set; }
        #endregion

        #region Constructors
        public Account()
        {
        }
        #endregion

        #region Method
        public bool CheckPassword(string password) => password == Password;
        public bool Deposit(double amount)
        {
            if (amount <= 0) return false;
            Balance += amount;
            return true;

        }

        public double GetBalance()=>Balance;
        public bool Withdrow(double amount)
        {
            if (amount <= 0) return false;
            if (amount >Balance) return false;
            Balance -= amount;
            return true;
        }
        #endregion
    }
}
