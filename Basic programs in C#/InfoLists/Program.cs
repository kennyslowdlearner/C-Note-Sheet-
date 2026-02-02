using System;
using System.Collections.Generic;

namespace InfoLists
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>(), addresses = new List<string>(), ages = new List<string>(), pstatus = new List<string>(); ;

            Console.WriteLine("Hello! RUNTIME INFO LIST IS RUNNING!");
            Console.Write("Number of entities: ");
            int entities = int.Parse(Console.ReadLine());

            for (int a = 1; a <= entities; a++)
            {
                Console.WriteLine("\n");
                Console.Write("Name: ");
                string name = Console.ReadLine();
                names.Add(name);

                Console.Write("Address: ");
                string address = Console.ReadLine();
                addresses.Add(address);

                Console.Write("Age: ");
                int age = Convert.ToInt32(Console.ReadLine());
                ages.Add(age.ToString());

                Console.Write("Status (T : L): ");
                char stats = Convert.ToChar(Console.ReadLine());
                switch (stats)
                {
                    case 't':
                    case 'T':
                        pstatus.Add("Employed");
                        break;

                    case 'l':
                    case 'L':
                        pstatus.Add("Unemployed");
                        break;

                    default:
                        pstatus.Add("UNRESOLVED / UNKNOWN");
                        break;
                }
            }

            Console.WriteLine("\n\n\n");
            Console.WriteLine($"Name:{-20}Address:{-20} Age:{-20}Status:{-20}");
            foreach (var infoList in names)
            {
                int index = names.IndexOf(infoList);
                Console.WriteLine($"{names[index],-20} {addresses[index],-20} {ages[index],-15} {pstatus[index],-15} ");
            }

            Console.ReadKey();
        }
    }
}
