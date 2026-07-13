using System;

namespace AssetManagementSystem.Helpers
{
    public static class InputHelper
    {
        // Read Integer
        public static int ReadInt(string message)
        {
            int value;

            Console.Write(message);

            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Invalid input. Enter a valid number: ");
            }

            return value;
        }

        // Read String
        public static string ReadString(string message)
        {
            string value;

            Console.Write(message);

            while (string.IsNullOrWhiteSpace(value = Console.ReadLine()))
            {
                Console.Write("Input cannot be empty. Enter again: ");
            }

            return value;
        }

        // Read Date
        public static DateTime ReadDate(string message)
        {
            DateTime date;

            Console.Write(message);

            while (!DateTime.TryParse(Console.ReadLine(), out date))
            {
                Console.Write("Invalid date. Enter again (dd-MM-yyyy): ");
            }

            return date;
        }
    }
}