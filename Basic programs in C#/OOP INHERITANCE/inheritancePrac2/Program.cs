using System;

namespace inheritancePrac2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Simple INHERITANCE Sample\n");


            //object instantiation
            Animal animal = new Animal();
            Pig pig = new Pig();
            Dog dog = new Dog();

            pig.Sound();
            dog.Sound();

        }


        //uses method overriding - 'when a child class has a method with the same name as a method in the parent class'
        class Animal
        {
            public virtual void Sound()
            {
                Console.WriteLine("This animal makes a sound!");
            }
        }

        class Pig : Animal
        {

            public override void Sound()
            {
                //Sound();
                Console.WriteLine("The pig says oink oink");
            }
        }

        class Dog : Animal
        {
            public override void Sound()
            {
                //Sound();
                Console.WriteLine("The dog says aw aw");
            }
        }
    }
}
