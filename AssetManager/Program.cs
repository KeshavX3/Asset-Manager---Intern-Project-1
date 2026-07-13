using System;
using AssetManagementSystem.Models;
using AssetManagementSystem.Services;
using AssetManagementSystem.Helpers;

namespace AssetManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            AssetService<Book> bookService = new AssetService<Book>();
            AssetService<Hardware> hardwareService = new AssetService<Hardware>();
            AssetService<SoftwareLicense> softwareService = new AssetService<SoftwareLicense>();

            bool exit = false;

            while (!exit)
            {
                Console.Clear();

                Console.WriteLine("======================================");
                Console.WriteLine("      ASSET MANAGEMENT SYSTEM");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Add Asset");
                Console.WriteLine("2. Search Asset");
                Console.WriteLine("3. Update Asset");
                Console.WriteLine("4. Delete Asset");
                Console.WriteLine("5. Display All Assets");
                Console.WriteLine("6. Exit");
                Console.WriteLine("======================================");

                int choice = InputHelper.ReadInt("Enter your choice : ");

                switch (choice)
                {
                    case 1:
                        AddAsset(bookService, hardwareService, softwareService);
                        break;

                    case 2:
                        SearchAsset(bookService, hardwareService, softwareService);
                        break;

                    case 3:
                        updatedAsset(bookService, hardwareService, softwareService);
                        break;

                    case 4:
                        DeleteAsset(bookService, hardwareService, softwareService);
                        break;

                    case 5:
                        DisplayAssets(bookService, hardwareService, softwareService);
                        break;

                    case 6:
                        exit = true;
                        Console.WriteLine("\nThank You!");
                        break;

                    default:
                        Console.WriteLine("\nInvalid Choice.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private static void updatedAsset(AssetService<Book> bookService, AssetService<Hardware> hardwareService, AssetService<SoftwareLicense> softwareService)
        {
            throw new NotImplementedException();
        }

        static void AddAsset(
            AssetService<Book> bookService,
            AssetService<Hardware> hardwareService,
            AssetService<SoftwareLicense> softwareService)
        {
            Console.Clear();

            Console.WriteLine("========== ADD ASSET ==========");
            Console.WriteLine("1. Book");
            Console.WriteLine("2. Hardware");
            Console.WriteLine("3. Software License");

            int choice = InputHelper.ReadInt("Enter Asset Type: ");

            switch (choice)
            {
                case 1:
                    {
                        int id = InputHelper.ReadInt("Enter Book ID: ");
                        string name = InputHelper.ReadString("Enter Book Name: ");
                        string author = InputHelper.ReadString("Enter Author: ");
                        string publisher = InputHelper.ReadString("Enter Publisher: ");
                        int year = InputHelper.ReadInt("Enter Year: ");

                        Book book = new Book(id, name, author, publisher, year);

                        bookService.Add(book);

                        break;
                    }

                case 2:
                    {
                        int id = InputHelper.ReadInt("Enter Hardware ID: ");
                        string name = InputHelper.ReadString("Enter Hardware Name: ");
                        string manufacturer = InputHelper.ReadString("Enter Manufacturer: ");
                        DateTime purchaseDate = InputHelper.ReadDate("Enter Purchase Date: ");
                        int warranty = InputHelper.ReadInt("Enter Warranty (Months): ");

                        Hardware hardware = new Hardware(
                            id,
                            name,
                            manufacturer,
                            purchaseDate,
                            warranty);

                        hardwareService.Add(hardware);

                        break;
                    }

                case 3:
                    {
                        int id = InputHelper.ReadInt("Enter Software ID: ");
                        string name = InputHelper.ReadString("Enter Software Name: ");
                        string vendor = InputHelper.ReadString("Enter Vendor: ");
                        DateTime expiryDate = InputHelper.ReadDate("Enter Expiry Date: ");
                        int users = InputHelper.ReadInt("Enter Licensed Users: ");

                        SoftwareLicense software = new SoftwareLicense(
                            id,
                            name,
                            vendor,
                            expiryDate,
                            users);

                        softwareService.Add(software);

                        break;
                    }

                default:
                    Console.WriteLine("\nInvalid Choice.");
                    break;
            }
        }
                static void SearchAsset(
            AssetService<Book> bookService,
            AssetService<Hardware> hardwareService,
            AssetService<SoftwareLicense> softwareService)
        {
            Console.Clear();

            Console.WriteLine("========== SEARCH ASSET ==========");
            Console.WriteLine("1. Book");
            Console.WriteLine("2. Hardware");
            Console.WriteLine("3. Software License");

            int choice = InputHelper.ReadInt("Enter Asset Type: ");
            int id = InputHelper.ReadInt("Enter Asset ID: ");

            switch (choice)
            {
                case 1:
                    Book book = bookService.Search(id);

                    if (book != null)
                        book.Display();
                    else
                        Console.WriteLine("\nBook Not Found.");

                    break;

                case 2:
                    Hardware hardware = hardwareService.Search(id);

                    if (hardware != null)
                        hardware.Display();
                    else
                        Console.WriteLine("\nHardware Not Found.");

                    break;

                case 3:
                    SoftwareLicense software = softwareService.Search(id);

                    if (software != null)
                        software.Display();
                    else
                        Console.WriteLine("\nSoftware License Not Found.");

                    break;

                default:
                    Console.WriteLine("\nInvalid Choice.");
                    break;
            }
        }
                static void DeleteAsset(
            AssetService<Book> bookService,
            AssetService<Hardware> hardwareService,
            AssetService<SoftwareLicense> softwareService)
        {
            Console.Clear();

            Console.WriteLine("========== DELETE ASSET ==========");
            Console.WriteLine("1. Book");
            Console.WriteLine("2. Hardware");
            Console.WriteLine("3. Software License");

            int choice = InputHelper.ReadInt("Enter Asset Type: ");
            int id = InputHelper.ReadInt("Enter Asset ID: ");

            bool deleted = false;

            switch (choice)
            {
                case 1:
                    deleted = bookService.Delete(id);
                    break;

                case 2:
                    deleted = hardwareService.Delete(id);
                    break;

                case 3:
                    deleted = softwareService.Delete(id);
                    break;

                default:
                    Console.WriteLine("\nInvalid Choice.");
                    return;
            }

            if (deleted)
                Console.WriteLine("\nAsset Deleted Successfully.");
            else
                Console.WriteLine("\nAsset Not Found.");
        }
                static void DisplayAssets(
            AssetService<Book> bookService,
            AssetService<Hardware> hardwareService,
            AssetService<SoftwareLicense> softwareService)
        {
            Console.Clear();

            Console.WriteLine("=========== BOOKS ===========");
            bookService.DisplayAll();

            Console.WriteLine("\n=========== HARDWARE ===========");
            hardwareService.DisplayAll();

            Console.WriteLine("\n======= SOFTWARE LICENSES =======");
            softwareService.DisplayAll();
        }
    }}