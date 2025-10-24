using System;

namespace RestaurantApp
{
    public class Customer
    {
        private string _name;
        private double _balance;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public double Balance
        {
            get { return _balance; }
            private set { _balance = value; }
        }

        public Customer(string name, double initialBalance)
        {
            _name = name;
            _balance = initialBalance;
        }

        public bool Pay(double amount)
        {
            if (amount <= _balance)
            {
                _balance -= amount;
                return true;
            }
            else
            {
                Console.WriteLine("Insufficient balance!");
                return false;
            }
        }
    }
}
