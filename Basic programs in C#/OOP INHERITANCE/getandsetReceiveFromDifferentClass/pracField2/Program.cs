using System;
using System.Runtime.InteropServices;

namespace pracField2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name, idNumber;
            int choice, days;
            string bookBorrow, bookRent, bookRead;

            Console.WriteLine("LIBRARY SIGN IN SYSTEM");
            Console.Write("Enter full name: ");
            name = Console.ReadLine();
            Console.Write("Enter ID Number: ");
            idNumber = Console.ReadLine();

            Student student = new Student(name, idNumber);

            Console.Write("\nPlease select the following services below: ");
            Console.WriteLine("1. Borrow book/s");
            Console.WriteLine("2. Rent book/s");
            Console.WriteLine("3. Read book/s");
            Console.Write("Enter your choice here: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter the title of the book you wish to borrow: ");
                    bookBorrow = Console.ReadLine();

                    Console.Write("Enter day/s to borrow: ");
                    days = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Rate per day: PhP 20.00");
                    borrowBook bookb = new borrowBook(name, idNumber, bookBorrow, days);

                    bookb.calculateBorrow();

                    break;

                case 2:

                    Console.Write("Enter the title of the book you wish to rent: ");
                    bookRent = Console.ReadLine();

                    Console.Write("Enter the number of days to rent: ");
                    days = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Rent rate per day: 35.00");

                    rentBook bookR = new rentBook(name, idNumber, bookRent, days);

                    bookR.rentDue();

                    break;

                case 3:

                    Console.Write("Enter the title of the book you wish to rent: ");
                    bookRead = Console.ReadLine();


                    Console.WriteLine("Rent rate per day: 0.00");

                    readBooks bookRD = new readBooks(name, idNumber, bookRead);

                    bookRD.readBook();

                    break;

                default:
                    Console.WriteLine("Please try it again. thanks.");
                    break;

            }
        }

        internal class Student
        {
            private protected string name, idNumber;

            public Student (string name, string idNumber)
            {
                this.name = name;
                this.idNumber = idNumber;

            }

            public string Name
            {
                get { return this.name; }
                set { this.name = value; }
            }

            public string IDNumber
            {
                get { return this.idNumber; }
                set { this.idNumber = value; }
            }

            internal void Header()
            {
                Console.WriteLine($"Hello {this.name}, student no, {this.idNumber}!");
            }

        }

        internal class borrowBook : Student
        {
            private string bookBorrow;
            private int days;
            private int total;
            internal borrowBook (string name, string idNumber, string  bookBorrow, int days) : base (name, idNumber)
            {
                this.bookBorrow = bookBorrow;
                this.days = days;
            }

            public string Borrowbook
            {
                get { return this.bookBorrow;  }
                set { this.bookBorrow = value; }
            }

            public int Days
            {
                get { return this.days; }
                set { this.days = value; }
            }

            internal void calculateBorrow()
            {
                total = this.days * 20;

                Header();
                Console.WriteLine($"Number of days: {this.days}");
                Console.WriteLine($"Total due: PHP {this.total}");
                Console.WriteLine("Thank you and come again!");
            }

        }

        internal class rentBook : Student
        {
            private string bookRent;
            private int days;
            private int total;

            internal rentBook (string name, string idNumber, string bookRent, int days) : base (name, idNumber)
            {
                this.bookRent = bookRent;  
                this.days = days;
            }

            internal void rentDue ()
            {
                total = this.days * 35;

                Header();
                Console.WriteLine($"Number of days: {this.days}");
                Console.WriteLine($"Total due: PHP {this.total}");
                Console.WriteLine("Thank you and come again!");
            }
        }

        internal class readBooks : Student
        {
            private string bookName;

            internal readBooks (string name, string idNumber, string bookRead) : base (name, idNumber)
            {
                this.bookName = bookRead;
            }

            internal void readBook()
            {
                Header();
                Console.WriteLine($"Availability: Available");
                Console.WriteLine($"Total due: PHP 0.00");
                Console.WriteLine("Thank you and come again!");
            }

        }
        }
        
}



