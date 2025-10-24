using System;

namespace RestaurantApp
{
    public class Drink : MenuItem
    {
        public bool IsCold { get; set; }

        public Drink(string name, double price, bool isCold)
            : base(name, price)
        {
            IsCold = isCold;
        }

        public override void DisplayInfo()
        {
            string temp = IsCold ? "Cold" : "Hot";
            Console.WriteLine($"Drink: {Name} ({temp}) - ${Price}");
        }
    }
}