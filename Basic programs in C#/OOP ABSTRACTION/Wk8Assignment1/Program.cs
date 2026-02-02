using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Wk8Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            char option;

            try
            {
                do
                {

                    Console.WriteLine("Mouse and Cat Relationship");
                    Console.WriteLine();

                    Console.WriteLine("Which one would you like to run?");
                    Console.WriteLine("1. Cat");
                    Console.WriteLine("2. Mouse");
                    Console.Write("Enter choice: ");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter the name of the cat: ");
                    string catName = Console.ReadLine();

                    Animal animal;

                    switch (choice)
                    {
                        case 1:
                            animal = new Cat(catName);
                            animal.Run();
                            animal.Back();
                            animal.GetVelocity();

                            Cat cat = new Cat(catName);
                            cat.Eat();
                            cat.Drink();

                            break;

                        case 2:
                            animal = new Mouse();
                            animal.Run();
                            animal.Back();
                            animal.GetVelocity();

                            Mouse mouse = new Mouse();
                            mouse.Eat();
                            mouse.Drink();
                            break;

                        default:
                            Console.WriteLine("Choose between two animals!");
                            break;
                    }

                    Console.Write("\nDo you want to iterate again? (y/n): ");
                    option = Convert.ToChar(Console.ReadLine());
                    Console.WriteLine();
                } while (option == 'y' || option == 'Y');
            }

            catch (FormatException)
            {
                Console.WriteLine("ERROR! PLEASE INPUT THE RIGHT VALUE. Try again later.");
            }
            Console.ReadKey();

        }
    }

    interface ICanMove //interface main
    {
        void Run();
        void Back();
        void GetVelocity();
    }
    abstract class Animal : ICanMove
    {
        private protected double meters;
        private protected double time;
        private protected double getVelocity;
        public void Run()
        {
            Console.Write("Enter its distance from the origin in meters: ");
            this.meters = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter the time it took to cover the distance in seconds: ");
            this.time = Convert.ToDouble(Console.ReadLine());
        }

        public abstract void Back();
        public abstract void GetVelocity();
    }
    interface ICanEat //interface 2
    {
        void Eat();
    }

    interface ICanDrink //interface 3
    {
        void Drink();
    }
    internal class Cat : Animal, ICanEat, ICanDrink
    {
        private string catname;

        public Cat(string catName)
        {
            this.catname = catName;
        }

        public override void GetVelocity()
        {
            this.getVelocity = this.meters / this.time;
            Console.WriteLine($"{this.catname}'s velocity reached " + Math.Round(this.getVelocity, 2) + " m/s.");
        }

        public override void Back()
        {
            Console.WriteLine($"\nThe mouse is running away from {this.catname}.");
        }
        public void Eat()
        {
            Console.WriteLine($"\n{this.catname} eats mouse whenever she likes.");
        }

        public void Drink()
        {
            Console.WriteLine($"{this.catname} drinks clean milk and water.");
        }
    }

    internal class Mouse : Animal, ICanEat, ICanDrink
    {
        public void Eat()
        {
            Console.WriteLine("\nThe mouse eats cheese everyday.");
        }

        public void Drink()
        {
            Console.WriteLine("The mouse also drinks clean water and milk from the cat's.");
        }

        public override void Back()
        {
            Console.WriteLine($"\nThe cat runs away from the mouse.");
        }
        public override void GetVelocity()
        {
            this.getVelocity = this.meters / this.time;
            Console.WriteLine($"The mouse's velocity reached " + Math.Round(this.getVelocity, 2) + " m/s.");
        }
    }

}
