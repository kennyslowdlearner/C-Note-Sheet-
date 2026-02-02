using System;
using System.Globalization;

namespace InheritanceGeneral
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name, address;
            int age, choice;

            try
            {

                Console.WriteLine("Simulation Only\n");
                Console.Write("Enter name: ");
                name = Console.ReadLine();

                Console.Write("Enter current address: ");
                address = Console.ReadLine();

                Console.Write("Enter current age: ");
                age = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Who do you want to call? ");
                Console.WriteLine("1. Cats");
                Console.WriteLine("2. Dogs");
                Console.WriteLine("3. Humans");
                Console.WriteLine("4. Another class");
                Console.Write("Enter choice: ");
                choice = Convert.ToInt32(Console.ReadLine());

                Personal personal = new Personal(name, address, age);
                personal.header();

                Cats cats = new Cats(name, address, age);
                Dogs dogs = new Dogs(name, address, age);
                Humans humans = new Humans(name, address, age);
                Different different = new Different();

                switch (choice)
                {
                    case 1:
                        cats.cats();
                        break;

                    case 2:
                        dogs.dogs();
                        break;

                    case 3:
                        humans.humans();
                        break;

                    case 4:
                        different.different(personal);
                        break;

                    default:
                        Console.WriteLine("Try again. LOL");
                        break;

                }

            }

            catch (FormatException)
            {
                Console.WriteLine("Please enter the right value or information asked.");
            }

            Console.ReadKey();
        }
    }

    internal class Personal
    {
        private string name, address;
        private int age;

        internal Personal(string name, string address, int age)
        {
            this.name = name;
            this.address = address;
            this.age = age;
        }
        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }

        public string Address
        {
            get { return this.address; }
            set { this.address = value; }
        }

        public int Age
        {
            get { return this.age; }
            set { this.age = value; }
        }
        
        internal void header()
        {
            Console.WriteLine($"\n{this.name} call somebody, and they are already {this.age} years old.");
            Console.WriteLine($"They are at {this.address}. So they call...");
        }
    }

    internal interface moveCats
    {
        void catsmove();
    }
    internal class Cats : Personal, moveCats
    {

        internal Cats(string name, string address, int age) : base(name, address, age)
        {
            //receiver
        }

        
        internal void cats()
        {
            //   header();
            Console.WriteLine("They are calling Java, Suki, Milky, and Kopi.");
            catsmove();
            Console.WriteLine($"{Name} is no longer alone. They are all happy at {Address}.");
        }

        public void catsmove()
        {
            Console.WriteLine("Cats are running.");
        }
    }

    internal interface dogsmove
    {
        void dogsMove();
    }
    internal class Dogs : Personal, dogsmove
    {

        internal Dogs(string name, string address, int age) : base(name, address, age)
        {
            //receiver
        }
        internal void dogs()
        {
        //    header();
            Console.WriteLine("They are calling Charlie, Bokbok, Teddy, and other dogs.");
            dogsMove();
            Console.WriteLine($"{Name} is no longer alone. They are all happy at {Address}.");
        }

        public void dogsMove()
        {
            Console.WriteLine("Dogs are coming");
        }
    }

    internal interface humanmove
    {
        void humanMove();
    }
    internal class Humans : Personal
    {
        internal Humans(string name, string address, int age) : base(name, address, age)
        {
            //receiver
        }
        internal void humans()
        {
        //    header();
            Console.WriteLine("They are calling his siblings.");
            humanMove();
            Console.WriteLine($"{Name} is no longer alone. They are all happy at {Address}.");
        }

        public void humanMove()
        {
            Console.WriteLine("Siblings did not listen. They don't want to run.");
        }
    }

    internal class Different 
    {
        internal void different (Personal personal)
        {
            string receivedName = personal.Name;
            string receivedAddress = personal.Address;
            int receivedAge = personal.Age;

            Console.WriteLine("From another different class. we are able to received: ");
            Console.WriteLine($"Name: {receivedName}");
            Console.WriteLine($"Address: {receivedAddress}");
            Console.WriteLine($"Age: {receivedAge}");
        }
    }
}
