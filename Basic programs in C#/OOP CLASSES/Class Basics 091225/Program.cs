using System;

namespace Class_Basics_091225
{
    internal class Program
    {
        static void Main()
        {
            string name, color;

            Console.WriteLine("Simulation of classes\n");

            //instantiate a cat object
            Cat cat = new Cat();
            Dog dog = new Dog();

            Console.Write("Cat or dog? [type only]: ");
            string choice = Console.ReadLine();

            if(choice == "DOG" || choice == "Dog" || choice == "dog")
            {
                Console.Write("Enter name of the cat: ");
                name = Console.ReadLine();
                Console.Write("Enter the color of the cat: ");
                color = Console.ReadLine();

                Dog dog1 = new Dog(name, color);
                dog1.bark();
                Console.ReadKey();
            }
            else if (choice == "CAT" || choice == "Cat" || choice == "cat")
            {
                Console.Write("Enter name of the cat: ");
                name = Console.ReadLine();
                Console.Write("Enter the color of the cat: ");
                color = Console.ReadLine();

                Cat cat1 = new Cat(name, color);
                cat1.meow();
                Console.ReadKey();
            }
               
        }
    }

    public class Cat
    {
        //fields
        private string name;
        private string color;

        //these are properties
        public string Name
        {
            get
            {
                return name;
            }

            set
            {
                this.name = value;
            }
        }

        public string Color
        {
            get
            {
                return color;
            }

            set
            {
                this.color = value;
            }
        }
        //constructors
        public Cat()
        {
            name = "Mimi";
            color = "Red";
        }

        public Cat(string name, string color)
        {
            this.name = name;
            this.color = color;
        }

        //methods
        public void meow()
        {
            Console.WriteLine($"{name} the color {color} says meow!");
        }

        

    }

    public class Dog
    {
        //fields
        private string name;
        private string color;

        //properties
        public string Name
        {
            get
            {
                return name;
            }

            set
            {
                this.name = value;
            }
        }

        public string Color
        {
            get
            {
                return color;
            }
            set
            {
                this.color = value;
            }

        }

        //constructors
        public Dog()
        {
            //defined values for each variables

            name = "Sky";
            color = "Brown";
        }

        public Dog(string name, string color)
        {
            //best for interactive projects
            this.name = name;
            this.color = color;
        }

        public void bark()
        {            
            Console.WriteLine($"\n{name} the color {color} says bark!"); 
        
        }

    }
}
