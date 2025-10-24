using System;

namespace RestaurantApp
{
    public abstract class MenuItem : IFoodItem
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public MenuItem(string name, double price)
        {
            Name = name;
            Price = price;
        }

        public abstract void DisplayInfo(); 
    }
}