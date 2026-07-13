using System;

namespace AssetManagementSystem.Models
{
    public class SoftwareLicense : Asset
    {
        public string Vendor { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int NumberOfUsers { get; set; }

        // Constructor
        public SoftwareLicense(int id, string name, string vendor,
                               DateTime expiryDate, int numberOfUsers)
            : base(id, name)
        {
            Vendor = vendor;
            ExpiryDate = expiryDate;
            NumberOfUsers = numberOfUsers;
        }

        // Overriding Display() method
        public override void Display()
        {
            Console.WriteLine("\n========== SOFTWARE LICENSE DETAILS ==========");
            Console.WriteLine($"ID               : {Id}");
            Console.WriteLine($"Name             : {Name}");
            Console.WriteLine($"Vendor           : {Vendor}");
            Console.WriteLine($"Expiry Date      : {ExpiryDate:dd-MM-yyyy}");
            Console.WriteLine($"Licensed Users   : {NumberOfUsers}");
        }
    }
}