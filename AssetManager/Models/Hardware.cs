using System;

namespace AssetManagementSystem.Models
{
    public class Hardware : Asset
    {
        public string Manufacturer { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int WarrantyMonths { get; set; }

        public Hardware(int id, string name, string manufacturer,
                        DateTime purchaseDate, int warrantyMonths)
            : base(id, name)
        {
            Manufacturer = manufacturer;
            PurchaseDate = purchaseDate;
            WarrantyMonths = warrantyMonths;
        }

        public override void Display()
        {
            Console.WriteLine("\n========== HARDWARE ==========");
            Console.WriteLine($"ID              : {Id}");
            Console.WriteLine($"Name            : {Name}");
            Console.WriteLine($"Manufacturer    : {Manufacturer}");
            Console.WriteLine($"Purchase Date   : {PurchaseDate:dd-MM-yyyy}");
            Console.WriteLine($"Warranty(Months): {WarrantyMonths}");
        }
    }
}