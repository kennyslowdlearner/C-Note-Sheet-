using System;

namespace practiceField
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Encapsulation Sample");
            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());

            Subject subject = new Subject(name, age);

            Console.Write("Modify input? [y/n]: ");
            char ops = Console.ReadKey().KeyChar;
            Console.ReadLine();

            if (ops == 'y' || ops == 'Y')
            {
                Console.Write("\nEnter your new name: ");
                subject.gettingName = Console.ReadLine();
                Console.Write("Enter your new age: ");
                subject.gettingAge = int.Parse(Console.ReadLine());

                Console.WriteLine("New name: " + subject.gettingName);
                Console.WriteLine("New age: " + subject.gettingAge);
            }
            else if (ops == 'n' || ops == 'N')
            {
                Console.WriteLine("\nName: " + subject.gettingName);
                Console.WriteLine("Age: " + subject.gettingAge);
            }

            else
                Console.WriteLine("ENTER A VALID RESPONSE");
        }

    }

    class Subject
    {
        private string Name;
        private int Age;

        public Subject (string name, int age)
        {
            Name = name;
            Age = age;
        }

        public string gettingName
        {
            get
            {
                return Name;
            }

            set
            {
                Name = value;
            }
        }

        public int gettingAge
        {
            get
            {
                return Age;
            }
            set
            {
                Age = value;
            }
        }
    }
}