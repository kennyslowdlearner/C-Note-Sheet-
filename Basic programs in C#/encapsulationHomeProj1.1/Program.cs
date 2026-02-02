using System;
using System.Collections.Generic;


namespace homeSecurity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>();

            Console.WriteLine("ENCAPSULATION WITH INHERITANCE CODE\n");
            Console.WriteLine("Home Security Deputy");
            Console.WriteLine("1. Register person");
            Console.Write("Enter option: ");
            int option = Convert.ToInt32(Console.ReadLine());

            switch (option)
            {
                case 1:
                    {
                        char confirm;


                        Console.Write("Enter x to register a person: ");
                        int numPeople = Convert.ToInt32(Console.ReadLine());

                        for (int ctr = 1; ctr <= numPeople; ctr++)
                        {
                            Console.Write("\nEnter name: ");
                            string name = Console.ReadLine();
                            Console.Write("Enter age: ");
                            int age = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter email address: ");
                            string email = Console.ReadLine();
                            Console.Write("Enter phone number: ");
                            long phone = Convert.ToInt64(Console.ReadLine());
                            Console.Write("Continue? [hit any key except x]: ");
                            confirm = Console.ReadKey().KeyChar;
                            Console.ReadLine();

                            Console.WriteLine("\n");
                            Person person = new Person (name, age, email, phone);


                            people.Add(person);
                            person.registerNow();

                        }

                        Console.WriteLine("PRINTING REGISTERED PEOPLE...");
                        Console.WriteLine("Registered person(s): ");

                        foreach (var listpeople in people)
                        {
                            listpeople.reviewApp();
                            Console.WriteLine("\n");
                        }

                    }
                    break;
                default:
                    Console.WriteLine("Invalid Response");
                    break;
            }
        }

        class Subject
        {
            private string Name { get; set; }
            private int Age { get; set; }
            private string Email { get; set; }
            private long Phone { get; set; }

            public Subject(string name, int age, string email, long phone)
            {
                this.Name = name;
                this.Age = age;
                this.Email = email;
                this.Phone = phone;
            }

            protected string newName => Name;
            protected int newAge => Age;
            protected string newEmail => Email;
            protected long newPhone => Phone;

        }

        class Person : Subject
        {
            //constructor
            public Person(string name, int age, string email, long phone) : base(name, age, email, phone) { }
            

            public void reviewApp()
            {
                Console.WriteLine($"Name: {newName} \nAge: {newAge}\nEmail: {newEmail}\nPhone: {newPhone}");
            }
            public void registerNow()
            {
                Console.WriteLine("Registered successfully!");
            }
        }

    }
}
