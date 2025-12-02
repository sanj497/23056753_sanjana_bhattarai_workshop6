namespace Task3
{
    using System;

    // Delegate Declaration
    delegate double DiscountStrategy(double price);

    class Program
    {
        public static double FestivalDiscount(double price)
        {
            return price - (price * 0.20);   
        }

        public static double SeasonalDiscount(double price)
        {
            return price - (price * 0.10);   
        }

        public static double NoDiscount(double price)
        {
            return price;   
        }

        public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
        {
            return strategy(originalPrice);   
        }

        static void Main()
        {
            double price = 1000;

            Console.WriteLine("Festival Discount: " +
                CalculateFinalPrice(price, FestivalDiscount));

            Console.WriteLine("Seasonal Discount: " +
                CalculateFinalPrice(price, SeasonalDiscount));

            Console.WriteLine("No Discount: " +
                CalculateFinalPrice(price, NoDiscount));

           
            Console.WriteLine("Lambda 30% Discount: " +
                CalculateFinalPrice(price, p => p - (p * 0.30)));
        }
    }

}
