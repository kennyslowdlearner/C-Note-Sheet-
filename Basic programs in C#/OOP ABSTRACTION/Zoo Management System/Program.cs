//practice test for abstract and interfaces
using System;

namespace Zoo_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ZOO MANAGEMENT SYSTEM");
            Console.WriteLine();

            Console.WriteLine("Caretaker details: ");
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            Console.Write("Enter age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Animal animal;
            
            animal = new Lion(name, age);
            Console.WriteLine();
            Console.WriteLine(animal.GetInfo());
            animal.MakeSound();

            Lion lion = new Lion(name, age);
            lion.ProvideCare();

            animal = new Elephant(name, age);
            Console.WriteLine();
            animal.GetInfo();
            animal.MakeSound();

            Elephant elephant = new Elephant(name, age);
            elephant.ProvideCare();

        }
    }

    interface IMakeSound
    {
        void MakeSound();
    }

    abstract class Animal : IMakeSound
    {
        private protected string name;
        private protected int age;

        public Animal (string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public virtual void MakeSound()
        {
            Console.WriteLine("Everyone makes a sound.");
        }

        internal abstract void ProvideCare();
        internal string GetInfo()
        {
            return $"Name: {this.name}, Age: {this.age}";
        }

    }

    internal class Lion : Animal
    {
        public Lion(string name, int age) : base(name, age) { }

        public override void MakeSound()
        {
            Console.WriteLine("Lion says Roarrrr");
        }

        internal override void ProvideCare()
        {
            Console.WriteLine("Feed meat and provide large enclosure.");
        }
    }

    internal class Elephant : Animal
    {
        public Elephant(string name, int age) : base(name, age) { }

        public override void MakeSound()
        {
            Console.WriteLine("Elephants sounds a trumpet sound...");
        }

        internal override void ProvideCare()
        {
            Console.WriteLine("Feed hay, provide water baths, and ensure space for exercise.");
        }
    }
}
