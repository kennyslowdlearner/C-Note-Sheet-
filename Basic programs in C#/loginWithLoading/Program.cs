using System;
using System.Threading;

namespace CreateAccountwithLoading
{
    class Program
    {
        static void Main(string[] args)
        {
            //for loading bar
            Console.CursorVisible = true; //to hide the blinking cursor
            int total = 20;

            int account = 0;
            char option;
            string firstName, lastName, emailAdd, username, password;
            long contactNumber, birthYear;

            Console.WriteLine("CREATE ACCOUNT SIMULATOR WITH LOADING");
            Console.WriteLine("Choose options available: ");
            Console.WriteLine("a. Create Account");
            Console.WriteLine("b. View Accounts");
            Console.Write("Enter options here: ");
            option = Console.ReadKey().KeyChar; // automatically receives the char without pressing enter

            switch (option)
            {
                case 'a':
                case 'A':
                    Console.WriteLine("\n");
                    Console.WriteLine("CREATING ACCOUNT: ");
                    Console.Write("Enter First Name: ");
                    firstName = Console.ReadLine();
                    Console.Write("Enter Last Name: ");
                    lastName = Console.ReadLine();
                    Console.Write("Enter Birthyear (YYYY): ");
                    birthYear = Convert.ToInt64(Console.ReadLine());
                    Console.Write("Enter Email Address: ");
                    emailAdd = Console.ReadLine();
                    Console.Write("Enter Contact Number: ");
                    contactNumber = Convert.ToInt64(Console.ReadLine());
                    Console.Write("Enter desired username: ");
                    username = Console.ReadLine();
                    Console.Write("Enter a strong password: ");
                    password = Console.ReadLine();

                    long ageLimit = DateTime.Now.Year - birthYear;
                    char confirm;

                    if (ageLimit < 18)
                        Console.WriteLine("Minors are not permitted to create account or join to this community.");
                    else
                    {
                        Console.WriteLine("Do you want to continue? (Y/N): ");
                        confirm = Console.ReadKey().KeyChar;

                        if (confirm == 'Y' || confirm == 'y')
                        {
                            for (int a = 0; a <= total; a++)
                            {
                                Console.Write("\r[");
                                Console.Write(new string('#', a));
                                Console.Write(new string('-', total - a));
                                Console.Write($"] {a * 5}%");
                                Thread.Sleep(500);
                            }

                            Console.WriteLine("\nAccount successfully created!");
                            account++;
                        }
                    }

                        break;
                case 'b':
                case 'B':

                    Console.WriteLine("\n\nVIEWING ACCOUNTS");
                    Console.WriteLine("Created account: " + account);
                    //Console.WriteLine($"1. {firstName} {lastName}");
                    break;

                default:

                    Console.WriteLine("\n\nYou hit the wrong choice. Try again later.");
                    break;
            }

        }
    }
}