using System;
using System.Data.SqlTypes;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

//with encapsulation, inheritance, polymorphism, and interface (no abstraction)
namespace Simple_Transportation_System
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string name, contactInfo;
            int choice;
            double payment;

            Console.WriteLine("Simple Transportation System");
            Console.WriteLine();

            Console.Write("Enter name: ");
            name = Console.ReadLine();
            Console.Write("Enter contact information: ");
            contactInfo = Console.ReadLine();
            Console.WriteLine();

            Console.WriteLine("Choose category: ");
            Console.WriteLine("1. Student/Senior Citizen");
            Console.WriteLine("2. Regular");
            Console.Write("Enter choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            Human human = new Human(name, contactInfo);
            StudentandSenior studs = new StudentandSenior(name, contactInfo);
            Regular regular = new Regular(name, contactInfo);

            switch (choice)
            {
                case 1:
                    Console.WriteLine("To: CIT University");
                    Console.Write("Enter amount to pay (PhP): ");
                    payment = Convert.ToDouble(Console.ReadLine());

                    studs.printReceipt();
                    studs.discount(payment);
                    studs.message();
                    break;

                case 2:
                    Console.WriteLine("To: CIT University");
                    Console.Write("Enter amount to pay (PhP): ");
                    payment = Convert.ToDouble(Console.ReadLine());

                    regular.printReceipt();
                    regular.regular(payment);
                    regular.message();
                    break;

                default:
                    Console.WriteLine("Error == Invalid response. Try again!");
                    break;
            }

            Console.ReadKey();


        }
    }

    internal class Human
    {
        private protected string name, contactInfo;

        public Human (string name, string contactInfo)
        {
            this.name = name;
            this.contactInfo = contactInfo;
        }

        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }

        public string Contactinfo
        {
            get { return this.contactInfo; }
            set { this.contactInfo = value; }
        }

        internal void header()
        {
            Console.WriteLine("----------ISSUED RECEIPT----------");
            Console.WriteLine($"Name: {this.name}");
            Console.WriteLine($"Contact information: {this.contactInfo}");
        }

        internal virtual void message()
        {
            Console.WriteLine("Take care always and amping!");
        }
    }

    interface Receipt
    {
        public void printReceipt();
    }

    internal class StudentandSenior : Human, Receipt
    {
        public StudentandSenior (string name, string contactInfo) : base(name, contactInfo) { }

        public void printReceipt()
        {
            Console.WriteLine("\n");
            Console.WriteLine("Printing receipt: Student and Senior Citizen");
            Console.WriteLine();
        }
        internal void discount(double payment)
        {
            double amount = 0;
            double discount = 0.15;
            double percentDiscount = 100 * discount;
            double fare = 50;
            double newFare = 0;
            
            if (payment > 0 && payment > fare)
            {
                amount = fare - (fare * discount);
                newFare = payment - amount;

                header();
                Console.WriteLine($"Fare: PhP {fare}");
                Console.WriteLine($"Discount: {percentDiscount}%");
                Console.WriteLine($"Discounted fare: PhP {newFare}");
                Console.WriteLine("Destination: to CIT University");
                Console.WriteLine("----------All rights reserved----------");
            }
            else if (payment > 0 && payment < fare)
            {
                Console.WriteLine("Insufficient funds. For cash in services, please check our website mimimeow.net");
            }

            
        }

        internal override void message()
        {
            Console.WriteLine("Take care always and amping!");
        }
    }

    internal class Regular : Human, Receipt
    {
        public Regular (string name, string contactInfo) : base (name, contactInfo) { }

        public void printReceipt()
        {
            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine("Printing receipt: Regular Citizen");
            Console.WriteLine();
        }
        internal void regular(double payment)
        {
            double amount = 0;
            double discount = 0.05;
            double percentDiscount = 100 * discount;
            double fare = 50;
            double newFare = 0;

            if (payment > 0 && payment > fare)
            {
                amount = fare - (fare * discount);
                newFare = payment - amount;

                header();
                Console.WriteLine($"Fare: PhP {fare}");
                Console.WriteLine($"Discount: {percentDiscount}%");
                Console.WriteLine($"Discounted fare: PhP {newFare}");
                Console.WriteLine("Destination: to CIT University");
                Console.WriteLine("----------All rights reserved----------");
            }
            else if (payment > 0 && payment < fare)
            {
                Console.WriteLine("Insufficient funds. For cash in services, please check our website mimimeow.net");
            }

            
        }

        internal override void message()
        {
            Console.WriteLine("Take care always and amping!");
        }
    }
}
