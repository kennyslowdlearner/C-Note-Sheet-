using System;


namespace Wk6Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                char choice;
                string usn, psw, name;
                int option, trip;

                do
                {
                    Console.WriteLine("\n===========================");
                    Console.WriteLine("SOUTH BUS BOOKING SYSTEM");
                    Console.WriteLine("===========================\n");

                    Console.WriteLine("1. Book A Trip");
                    Console.Write("Enter option: ");
                    option = Convert.ToInt32(Console.ReadLine());

                    if (option == 1)
                    {
                        Console.WriteLine("1. Cebu City to Oslob");
                        Console.WriteLine("2. Cebu City to Toledo");
                        Console.WriteLine("3. Cebu City to Pinamungajan");
                        Console.Write("Enter option: ");
                        trip = Convert.ToInt32(Console.ReadLine());

                        switch (trip)
                        { }
                            Console.Write("Enter name access: ");
                            usn = Console.ReadLine();
                            Console.Write("Enter password access: ");
                            psw = Console.ReadLine();
                            Console.Write("Enter name of your character: ");
                            name = Console.ReadLine();
                            Console.Write("Enter level of your character: ");
                            int level = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter health of your character: ");
                            int health = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter attack power of your character: ");
                            int power = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter defense power of your character: ");
                            int defense = Convert.ToInt32(Console.ReadLine());
                         }

                            
                    
                    }
                

                    else
                    {
                        Console.WriteLine("Enter a correct option available above.");
                    }
                        Console.Write("Is everything alreayd finalized? (y/n): ");
                        choice = Convert.ToChar(Console.ReadLine());

                        if (choice == 'y' || choice == 'Y')
                        {
                            Player baseclass = new Player();
                            baseclass.Account(name, usn, psw);
                            baseclass.characterStats(health, power, defense);

                            baseclass.displayPlayer();
                            Console.WriteLine("\nOnline:");
                            Console.WriteLine($"Name:\tHealth:");
                            Console.WriteLine($"{baseclass.access}\t{baseclass.charStats}");
                        }

                    } while (choice == 'n' || choice == 'N');

            }

            catch (FormatException)
            {
                Console.WriteLine("\n****************************************************");
                Console.WriteLine("Enter Y for YES and N for NO only. Please try again!");
                Console.WriteLine("****************************************************");
            }
           
        }
    

    internal class Player
    {
        private string username;
        private string password;
        private protected string name;
        private protected int health;
        private protected int power;
        private protected int defense;

        internal void Account (string name, string usn, string psw)
        {
            this.name = name;
            this.username = usn;
            this.password = psw;
        }

        internal void characterStats(int health, int power, int defense)
        {
            this.power = power;
            this.health = health;
            this.defense = defense;
        }

        internal int charStats //players can see health stats of this player
        {
            get
            {
                return this.health;
            }
        }

        internal string access
        {
            get
            {
                return this.username;
               
            }
        }

        internal void displayPlayer()
        {
            Console.WriteLine("\nPlayer has been created! Player info:");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Current health: {health}");
            Console.WriteLine($"Current power: {power}");
            Console.WriteLine($"Maximum defense: {defense}");
        }
        

    }
}
