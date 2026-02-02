using System;

namespace prac1AbstractField
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Abstraction Practice Field");

            Console.WriteLine();
            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            Meow meow;
            
            meow = new Giraffe(name);
            meow.Eat();

            meow = new Owl(name);
            meow.Eat();

        }
    }

    internal abstract class Meow
    {
        internal abstract void Eat();
    }

    class Giraffe : Meow
    {
        private string name;

        public Giraffe (string name)
        {
            this.name = name;
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        internal override void Eat()
        {
            Console.WriteLine($"{this.name} is eating");
        }
    }

    internal class Owl : Meow
    {
        private string name;

        internal Owl (string name)
        {
            this.name = name;
        }
        internal override void Eat()
        {
            Console.WriteLine(this.name + " is not eating only sleep.");
        }
    }

}
