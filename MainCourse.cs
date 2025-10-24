using System;

namespace RestaurantApp
{
    public class MainCourse : MenuItem
    {
        public string Type { get; set; } 

        public MainCourse(string name, double price, string type)
            : base(name, price)
        {
            Type = type;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Main Course: {Name} - {Type} - ${Price}");
        }
    }
}
