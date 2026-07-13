namespace AssetManagementSystem.Helpers
{
    public static class InputHelper
    {
        public static int ReadInt(string message)
        {
            Console.Write(message);

            while (!int.TryParse(Console.ReadLine(), out int value))
            {
                Console.Write("Enter a valid number : ");
            }

            return value;
        }

        public static DateTime ReadDate(string message)
        {
            Console.Write(message);

            while (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                Console.Write("Enter valid date : ");
            }

            return date;
        }
    }
}