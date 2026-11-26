using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Assignment_
{
    internal class Program
    {
        private static List<LoginAttempt> attempts = new List<LoginAttempt>();
        private static List<SecurityAlert> alerts = new List<SecurityAlert>();

        private static readonly LoginDataLoader loader = new LoginDataLoader();
        private static readonly EventLogger logger = new EventLogger();
        private static readonly SecurityAnalyser analyser = new SecurityAnalyser(logger);
        private static readonly LoginDataService dataService = new LoginDataService();
        private static readonly ReportGenerator reportGenerator = new ReportGenerator();
        static void Main(string[] args)
        {
            bool running = true;

            while(running)
            {
                ShowMenu();
                int choice = InputValidator.ReadMenu(1, 6);
                running = HandleChoice(choice);
            }
            Console.WriteLine("Goodbye");
        }
        private static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("---- Login Security Monitor ----");
            Console.WriteLine("1. Load login data (JSON)");
            Console.WriteLine("2. Analyse login activity");
            Console.WriteLine("3. Search login attempts");
            Console.WriteLine("4. Sort login attempts");
            Console.WriteLine("5. View security report");
            Console.WriteLine("6. Exit");
        }
        private static bool HandleChoice(int choice)
        {
            switch (choice)
            {
                case 1:
                    LoadData();
                    return true;
                case 2:
                    AnalyseData();
                    return true;
                case 3:
                    SearchData();
                    return true;
                case 4:
                    SortData();
                    return true;
                case 5:
                    Console.WriteLine();
                    Console.WriteLine(reportGenerator.Generate(alerts));
                    return true;
                default:
                    return false;
            }
        }

        private static void LoadData()
        {
            string path = InputValidator.ReadText("Enter the path to the JSON file: ").Trim('"');

            List<LoginAttempt> loaded = loader.LoadFromJson(path);

            if (loaded.Count == 0)
            {
                Console.WriteLine("No valid login attempts were loaded.");
                return;
            }

            attempts = loaded;
            alerts = new List<SecurityAlert>();
            Console.WriteLine(attempts.Count + " login attempt(s) loaded.");
        }

        private static void AnalyseData()
        {
            if (!HasData())
                return;

            alerts = analyser.Analyse(attempts);
            Console.WriteLine("Analysis complete: " + alerts.Count + " alert(s) found. Results written to the log file.");
        }

        private static void SearchData()
        {
            if (!HasData())
                return;

            Console.WriteLine("1. Search by username");
            Console.WriteLine("2. Search by IP address");
            int option = InputValidator.ReadMenu(1, 2);

            List<LoginAttempt> results;

            if (option == 1)
            {
                string username = InputValidator.ReadText("Enter username: ");
                results = dataService.SearchByUsername(attempts, username);
            }
            else
            {
                string ip = InputValidator.ReadText("Enter IP address: ");
                while (!InputValidator.IsValidIP(ip))
                {
                    Console.WriteLine("That is not a valid IP address.");
                    ip = InputValidator.ReadText("Enter IP address: ");
                }
                results = dataService.SearchByIp(attempts, ip);
            }

            if (results.Count == 0)
                Console.WriteLine("No matching login attempts found.");
            else
                PrintAttempts(results);
        }

        private static void SortData()
        {
            if (!HasData())
                return;

            Console.WriteLine("Sort by:");
            Console.WriteLine("1. Username");
            Console.WriteLine("2. Date/time");
            Console.WriteLine("3. Number of failed attempts");
            int option = InputValidator.ReadMenu(1, 3);

            SortCriteria criteria;
            switch (option)
            {
                case 1:
                    criteria = SortCriteria.Username;
                    break;
                case 2:
                    criteria = SortCriteria.DateTime;
                    break;
                default:
                    criteria = SortCriteria.FailedCount;
                    break;
            }

            PrintAttempts(dataService.Sort(attempts, criteria));
        }

        private static bool HasData()
        {
            if (attempts.Count == 0)
            {
                Console.WriteLine("No login data loaded. Choose option 1 first.");
                return false;
            }
            return true;
        }

        private static void PrintAttempts(List<LoginAttempt> list)
        {
            Console.WriteLine();
            Console.WriteLine("Username        Date/time            IP address       Result");
            Console.WriteLine("---------------------------------------------------------------");

            foreach (LoginAttempt a in list)
            {
                string result = a.Successful ? "SUCCESS" : "FAILED";
                Console.WriteLine(a.Username.PadRight(15) + " " +
                                  a.Timestamp.ToString("yyyy-MM-dd HH:mm:ss") + "  " +
                                  a.IpAddress.PadRight(16) + " " + result);
            }
            Console.WriteLine(list.Count + " record(s) shown.");
        }
    }
}
