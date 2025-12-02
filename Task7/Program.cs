namespace Task7
{
    class Program
    {
        static void Main()
        {
            List<TourBooking> bookings = new List<TourBooking>
        {
            new TourBooking { CustomerName="Ram", Destination="Paris", Price=15000, DurationInDay=5, IsInternational=true },
            new TourBooking { CustomerName="Sita", Destination="Pokhara", Price=8000, DurationInDay=3, IsInternational=false },
            new TourBooking { CustomerName="Bikash", Destination="London", Price=20000, DurationInDay=7, IsInternational=true },
            new TourBooking { CustomerName="Anish", Destination="Chitwan", Price=12000, DurationInDay=6, IsInternational=false },
            new TourBooking { CustomerName="Rina", Destination="Kathmandu", Price=9500, DurationInDay=5, IsInternational=false },
            new TourBooking { CustomerName="Puja", Destination="Dubai", Price=18000, DurationInDay=4, IsInternational=true }
        };

            
            var report = bookings
                .Where(b => b.Price > 10000 && b.DurationInDay > 4) 
                .Select(b => new
                {
                    b.CustomerName,
                    b.Destination,
                    Category = b.IsInternational ? "International" : "Domestic",
                    b.Price,
                    b.DurationInDay
                }) 
                .OrderBy(b => b.Category) 
                .ThenBy(b => b.Price)     
                .ToList();

            Console.WriteLine("Tour Summary Report:\n");
            foreach (var item in report)
            {
                Console.WriteLine($"Customer: {item.CustomerName}");
                Console.WriteLine($"Destination: {item.Destination}");
                Console.WriteLine($"Category: {item.Category}");
                Console.WriteLine($"Price: Rs. {item.Price}");
                Console.WriteLine($"Duration: {item.DurationInDay} days");
                Console.WriteLine(new string('-', 40));
            }
        }
    }

  
    class TourBooking
    {
        public string CustomerName { get; set; }
        public string Destination { get; set; }
        public double Price { get; set; }
        public int DurationInDay { get; set; }
        public bool IsInternational { get; set; }
    }

}
