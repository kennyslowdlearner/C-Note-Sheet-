using System;

namespace interfacePracField
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Interface pracfield\n");

            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            Contract cats = new Felidae(name);
            cats.Eat();

            Contract dogs = new Doggies(name);
            dogs.Eat();

            Doggies dog = new Doggies(name);
            dogs.Eat();

        }
    }

    interface Contract
    {
        public void Eat();
    }

    internal class Felidae : Contract
    {
        private string name;
        internal Felidae (string name)
        {
            this.name = name;
        }

        public void Eat()
        {
            Console.WriteLine($"{this.name} do not eat grass.");
        }

        public void Dance()
        {
            Console.WriteLine($"{this.name} danced the night away.");
        }
    }

    internal class Doggies : Contract
    {
        private string name;

        internal Doggies (string name)
        {
            this.name = name;
        }

        public void Eat ()
        {
            Console.WriteLine($"{this.name} eats some rabbits nearby.");
        }

        public void Dance()
        {
            Console.WriteLine($"{this.name} dances Abracadabra by Lady Gaga.");
        }
    }
}
