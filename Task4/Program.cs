namespace Task4
{
    class Program
    {
        static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (int num in numbers)
            {
                if (condition(num))   
                {
                    Console.WriteLine(num);
                }
            }
        }

        static void Main()
        {
            int[] nums = { 2, 5, 12, 7, 18, 3, 20 };

            Console.WriteLine("Even Numbers:");
            ProcessNumbers(nums, n => n % 2 == 0);    

            Console.WriteLine("\nNumbers Greater Than 10:");
            ProcessNumbers(nums, n => n > 10);        
        }
    }
}
