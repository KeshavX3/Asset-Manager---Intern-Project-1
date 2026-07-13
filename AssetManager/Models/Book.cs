using System;

namespace AssetManagementSystem.Models
{
    public class Book : Asset
    {
        public string Author { get; set; }
        public string Publisher { get; set; }
        public int Year { get; set; }

        // Constructor
        public Book(int id, string name, string author, string publisher, int year)
            : base(id, name)
        {
            Author = author;
            Publisher = publisher;
            Year = year;
        }

        // Overriding the abstract Display() method
        public override void Display()
        {
            Console.WriteLine("\n========== BOOK DETAILS ==========");
            Console.WriteLine($"ID         : {Id}");
            Console.WriteLine($"Name       : {Name}");
            Console.WriteLine($"Author     : {Author}");
            Console.WriteLine($"Publisher  : {Publisher}");
            Console.WriteLine($"Year       : {Year}");
        }
    }
}