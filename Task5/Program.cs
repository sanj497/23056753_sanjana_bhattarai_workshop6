namespace Task5
{
    class Program
    {
        static void Main()
        {
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
            var squaredNumbers = numbers.Select(n => n * n).ToList();

            Console.WriteLine("Squared Numbers:");
            foreach (var n in squaredNumbers)
            {
                Console.WriteLine(n);
            }

            Console.WriteLine();

            List<Book> books = new List<Book>
        {
            new Book { Title = "C# Basics", Price = 800 },
            new Book { Title = "Advanced Java", Price = 1500 },
            new Book { Title = "Data Structures", Price = 1200 },
            new Book { Title = "SQL Guide", Price = 950 }
        };

            var premiumBooks = books.Where(b => b.Price > 1000);

            Console.WriteLine("Premium Books (Price > Rs. 1000):");
            foreach (var book in premiumBooks)
            {
                Console.WriteLine($"{book.Title} - Rs. {book.Price}");
            }

            Console.WriteLine();

            List<Student> students = new List<Student>
        {
            new Student { Name = "Ram" },
            new Student { Name = "Sita" },
            new Student { Name = "Bikash" },
            new Student { Name = "Anish" },
            new Student { Name = "Kiran" },
            new Student { Name = "Laxmi" },
            new Student { Name = "John" },
            new Student { Name = "Puja" },
            new Student { Name = "Rina" },
            new Student { Name = "Samir" }
        };

            var sortedStudents = students.OrderBy(s => s.Name);

            Console.WriteLine("Students Sorted Alphabetically:");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine(student.Name);
            }
        }
    }

    class Book
    {
        public string Title { get; set; }
        public double Price { get; set; }
    }

    class Student
    {
        public string Name { get; set; }
    }
}
