using System;
using System.Collections.Generic;

namespace RestaurantApp
{
    class Program
    {
        static void Main(string[] args)
        {
            
            List<MenuItem> menu = new List<MenuItem>
            {
                new MainCourse("Grilled Chicken", 15.0, "Non-Veg"),
                new MainCourse("Vegetable Pasta", 10.0, "Veg"),
                new Drink("Orange Juice", 5.0, true),
                new Drink("Hot Coffee", 3.5, false)
            };

            Restaurant restaurant = new Restaurant();

          
            restaurant.OrderCompleted += (msg) => Console.WriteLine("\n[EVENT] " + msg);

            restaurant.ShowMenu(menu);

           
            Customer customer = new Customer("Sara", 50);
            Console.WriteLine($"\nCustomer: {customer.Name} | Balance: ${customer.Balance}");

            
            restaurant.AddOrder(menu[0]); 
            restaurant.AddOrder(menu[2]); 

            
            restaurant.CompleteOrder(customer);

            
            double total = 20;
            double discounted = RestaurantHelper.CalculateDiscount(total, 10); 
            Console.WriteLine($"\nPrice after discount: ${discounted}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}