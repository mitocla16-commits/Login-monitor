using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_
{
    public static class InputValidator
    {
        public static int ReadMenu(int min, int max)
        {
            while (true) 
            {
                Console.WriteLine("Enter your choice (" + min + "-" + max + "): ");
                string input = Console.ReadLine();

                int choice;
                if (int.TryParse(input, out choice) && choice >= min && choice <= max)
                    return choice;

                Console.WriteLine("Invalid choice. Please enter a number between "+min+" and "+max+".");
            }
        }

        public static string ReadText(string prompt)
        {
            while (true) 
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Input cannot be empty. Try again");
            } 
        }
        public static bool IsValidIP(string ip)
        {
            if(string.IsNullOrWhiteSpace(ip))
                return false;

            string[] parts = ip.Trim().Split('.');
            if (parts.Length != 4 ) 
                return false;

            IPAddress address;
            return IPAddress.TryParse(ip.Trim(), out address);
        }
    }
}
