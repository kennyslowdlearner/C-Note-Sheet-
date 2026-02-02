using System;
using System.Collections.Generic;

namespace InfoListwithLoop
{
    internal class Program
    {
        List<string> names = new List<string>(), addresses = new List<string>(), ages = new List<string>(), pstatus = new List<string>();
        public void Main()
        {
            Console.WriteLine("LOOP - UNLIMITED TIME INFOLIST DURING RUNTIME");
            while (true)
            {
                Console.WriteLine("Choose options:");
                Console.WriteLine("1. Add information to the existing list");
                Console.WriteLine("2. View information to the current list");
                Console.WriteLine("3. Delete information to the current list");
                Console.WriteLine("4. Edit information to the current list");
                Console.Write("Enter option: ");
                int option = Convert.ToInt32(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        AddInfo();
                        break;
                    case 2:
                        ViewInfo();
                        break;
                    case 3:
                        DeleteInfo();
                        break;
                    case 4:
                        UpdateInfo();
                        break;
                    default:
                        Console.WriteLine("Make sure to enter correct option!");
                        break;
                }
            }
        }

        public void AddInfo()
        {
            Console.WriteLine("\n\nADD INFORMATION SECTION:");
            Console.Write("Enter number of enties: ");
            int entries = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= entries; i++)
            { 
                Console.Write("Name: ");
                names.Add(Console.ReadLine());

                Console.Write("Address: ");
                addresses.Add(Console.ReadLine());

                Console.Write("Age: ");
                int age = Convert.ToInt32(Console.ReadLine());
                ages.Add(age.ToString());

                Console.Write("Status (T/L): ");
                string stats = Console.ReadLine();
                switch (stats)
                {
                    case "t":
                    case "T":
                        pstatus.Add("EMPLOYED - ELIGIBLE");
                        break;
                    case "l":
                    case "L":
                        pstatus.Add("UNEMPLOYED - NOT ELIGIBLE");
                        break;
                    default:
                        Console.WriteLine("Make sure to enter a valid response!");
                        break;
                }

            }
        }

        public void ViewInfo()
        {
            int ctr = 0;
            Console.WriteLine("\n\nVIEW INFORMATION SECTION: ");

            Console.WriteLine($"Name{-20}Address{-20}Age{-20}Status{-20}");
            foreach (var views in names)
            {
                int index = names.IndexOf(views);
                Console.WriteLine($"{names[index],-20}{addresses[index],-20}{ages[index],-20}{pstatus[index],-20}");

            }
        }

        public void DeleteInfo()
        {
            Console.WriteLine("DELETE INFORMATION SECTION: ");
            Console.Write("Enter name to delete: ");
            string delname = Console.ReadLine();

            if (names.Contains(delname))
            {
                int index = names.IndexOf(delname);

                names.RemoveAt(index);
                addresses.RemoveAt(index);
                ages.RemoveAt(index);
                pstatus.RemoveAt(index);
            }
            else
            {
                Console.WriteLine("Name not found!");
            }

            Console.WriteLine("Successfully deleted!");
        }

        public void UpdateInfo()
        {
                       Console.WriteLine("UPDATE INFORMATION SECTION: ");
            Console.Write("Enter name to update: ");
            string upname = Console.ReadLine();
            if (names.Contains(upname))
            {
                int index = names.IndexOf(upname);
                Console.Write("New Name: ");
                names[index] = Console.ReadLine();
                Console.Write("New Address: ");
                addresses[index] = Console.ReadLine();
                Console.Write("New Age: ");
                int age = Convert.ToInt32(Console.ReadLine());
                ages[index] = age.ToString();
                Console.Write("New Status (T/L): ");
                string stats = Console.ReadLine();
                switch (stats)
                {
                    case "t":
                    case "T":
                        pstatus[index] = "EMPLOYED - ELIGIBLE";
                        break;
                    case "l":
                    case "L":
                        pstatus[index] = "UNEMPLOYED - NOT ELIGIBLE";
                        break;
                    default:
                        Console.WriteLine("Make sure to enter a valid response!");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Name not found!");
            }
            Console.WriteLine("Successfully updated!");
        }
    }
}
