using System;
using System.Collections.Generic;

namespace RestaurantApp
{
    
    public delegate void OrderEventHandler(string message);

    public class Restaurant
    {
    
        public event OrderEventHandler OrderCompleted;

        private List<MenuItem> orders = new List<MenuItem>();

        public void AddOrder(MenuItem item)
        {
            if (item == null) return;
            orders.Add(item);
            Console.WriteLine($"Added to order: {item.Name}");
        }

        public void CompleteOrder(Customer customer = null)
        {
            double total = 0;
            foreach (var item in orders)
                total += item.Price;

            if (customer != null)
            {
                bool paid = customer.Pay(total);
                if (paid)
                    OrderCompleted?.Invoke($"Order completed! Total amount: ${total} (paid by {customer.Name})");
                else
                    OrderCompleted?.Invoke($"Order could not be completed. Customer {customer.Name} has insufficient balance. Total: ${total}");
            }
            else
            {
                OrderCompleted?.Invoke($"Order completed! Total amount: ${total}");
            }

            orders.Clear();
        }

        public void ShowMenu(List<MenuItem> menu)
        {
            Console.WriteLine("\n--- MENU ---");
            foreach (var item in menu)
                item.DisplayInfo();
        }
    }
}