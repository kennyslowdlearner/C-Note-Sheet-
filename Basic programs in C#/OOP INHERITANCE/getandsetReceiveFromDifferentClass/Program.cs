using System;

namespace getandsetReceiveFromDifferentClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name, address;
            int age;

            Console.WriteLine("Get and Set accessors received from other different class\n");
            Console.Write("Enter name: ");
            name = Console.ReadLine();

            Console.Write("Enter address: ");
            address = Console.ReadLine();   

            Console.Write("Enter age: ");
            age = Convert.ToInt32(Console.ReadLine());

            PersonalInfo personal = new PersonalInfo(name, address, age);
            classJammer jam = new classJammer();

            Console.WriteLine("Private information received!");
            personal.InfoPrivate();

            Console.WriteLine("\nTrying to jam private class...");
            Console.WriteLine("Mission complete: ");
            jam.JammerInfo(personal);
        }
    }

    internal class PersonalInfo
    {
        private string name, address;
        private int age;

        internal PersonalInfo (string name, string address, int age)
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

        internal void InfoPrivate()
        {
            Console.WriteLine("Private information received: ");
            Console.WriteLine($"Name: {this.name}");
            Console.WriteLine($"Address: {this.address}");
            Console.WriteLine($"Age: {this.age}");
        }
    }

    internal class classJammer
    {
        internal void JammerInfo (PersonalInfo person)
        {
            string name = person.Name;
            string address = person.Address;
            int age = person.Age;

            Console.WriteLine("PRIVATE CLASS JAMMED");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Address: {address}");
            Console.WriteLine($"Age {age}");
        }
    }
}
