namespace Task2
{

    using System;

    // Delegates 
    delegate int Calculate(int a, int b);
    delegate double DiscountStrategy(double price);

    class Program
    {
        // Add & Subtract 
        public static int Add(int x, int y)
        {
            return x + y;
        }

        public static int Subtract(int x, int y)
        {
            return x - y;
        }

        // Discount Methods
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

        static void Main()
        {
            // Using Calculate Delegate 
            Calculate calcAdd = Add;
            Console.WriteLine("Addition: " + calcAdd(10, 5));

            Calculate calcSub = Subtract;
            Console.WriteLine("Subtraction: " + calcSub(10, 5));

            // Using DiscountStrategy Delegate 
            double price = 1000;

            DiscountStrategy ds = FestivalDiscount;
            Console.WriteLine("Festival Discount Price: " + ds(price));

            ds = SeasonalDiscount;
            Console.WriteLine("Seasonal Discount Price: " + ds(price));

            ds = NoDiscount;
            Console.WriteLine("No Discount Price: " + ds(price));
        }
    }

}
