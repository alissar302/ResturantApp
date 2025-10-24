using System;
using System.Collections.Generic;

namespace RestaurantApp
{
    public static class RestaurantHelper
    {
        public static double CalculateDiscount(double total, double percentage)
        {
            if (percentage < 0) percentage = 0;
            if (percentage > 100) percentage = 100;
            return total - (total * (percentage / 100));
        }

        public static bool ValidatePrice(double price)
        {
            return price > 0;
        }
    }
}