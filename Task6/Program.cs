namespace Task6
{
  
    class Program
    {
        static void Main()
        {
            // Aggregation Operators 
            List<CashierSales> salesList = new List<CashierSales>
        {
            new CashierSales { CashierName = "Ram", Sales = 2500 },
            new CashierSales { CashierName = "Sita", Sales = 3000 },
            new CashierSales { CashierName = "Bikash", Sales = 1500 },
            new CashierSales { CashierName = "Anish", Sales = 4000 }
        };

            int totalCashiers = salesList.Count();
            double totalSales = salesList.Sum(c => c.Sales);
            double highestSales = salesList.Max(c => c.Sales);
            double lowestSales = salesList.Min(c => c.Sales);
            double averageSales = salesList.Average(c => c.Sales);

            Console.WriteLine("---- Aggregation Operators ----");
            Console.WriteLine($"Total Cashiers: {totalCashiers}");
            Console.WriteLine($"Total Sales: Rs. {totalSales}");
            Console.WriteLine($"Highest Sales: Rs. {highestSales}");
            Console.WriteLine($"Lowest Sales: Rs. {lowestSales}");
            Console.WriteLine($"Average Sales: Rs. {averageSales}");
            Console.WriteLine();

            //Quantifier Operators 
            List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "Ram", Age = 20 },
            new Applicant { Name = "Sita", Age = 17 },
            new Applicant { Name = "Bikash", Age = 16 },
            new Applicant { Name = "Anish", Age = 22 }
        };

            bool anyUnder18 = applicants.Any(a => a.Age < 18);
            bool allAbove16 = applicants.All(a => a.Age > 16);

            Console.WriteLine("---- Quantifier Operators ----");
            Console.WriteLine("Any applicant under 18: " + anyUnder18);
            Console.WriteLine("All applicants above 16: " + allAbove16);
            Console.WriteLine();

            // Element Operators 
            List<Music> songs = new List<Music>
        {
            new Music { Title = "Song A", Duration = 180 }, // 3 min
            new Music { Title = "Song B", Duration = 240 }, // 4 min
            new Music { Title = "Song C", Duration = 300 }, // 5 min
            new Music { Title = "Song D", Duration = 600 }  // 10 min
        };

            var firstSong = songs.First();
            var lastSong = songs.Last();
            var firstAbove4Min = songs.First(s => s.Duration > 240); 
            var firstAbove10Min = songs.FirstOrDefault(s => s.Duration > 600); 

            Console.WriteLine("---- Element Operators ----");
            Console.WriteLine("First Song: " + firstSong.Title);
            Console.WriteLine("Last Song: " + lastSong.Title);
            Console.WriteLine("First Song Above 4 Minutes: " + firstAbove4Min.Title);
            Console.WriteLine("First Song Above 10 Minutes: " + (firstAbove10Min != null ? firstAbove10Min.Title : "No song found"));
        }
    }

    class CashierSales
    {
        public string CashierName { get; set; }
        public double Sales { get; set; }
    }

    class Applicant
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Music
    {
        public string Title { get; set; }
        public int Duration { get; set; } 
    }

}
