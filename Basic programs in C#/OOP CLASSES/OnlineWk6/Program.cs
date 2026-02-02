using System;


namespace OnlineWk6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int option, choices;
            string name, address, email, contactNumber;
            double tickets;
            char confirm;

            try
            {

                Console.WriteLine("\n=======================================");
                Console.WriteLine("Cebu South Bus Online Booking System");
                Console.WriteLine("=======================================\n");

                Console.WriteLine("1. Book a Ticket");
                Console.Write("Enter option: ");
                option = Convert.ToInt32(Console.ReadLine());

                if (option == 1)
                {
                    Console.Write("Enter name: ");
                    name = Console.ReadLine();
                    Console.Write("Enter home address: ");
                    address = Console.ReadLine();
                    Console.Write("Enter email address: ");
                    email = Console.ReadLine();
                    Console.Write("Enter contact number: ");
                    contactNumber = Console.ReadLine();
                    Console.Write("Quantity of tickets: ");
                    tickets = Convert.ToDouble(Console.ReadLine());


                    Console.WriteLine("\nChoose available destination");
                    Console.WriteLine("1. Cebu City to Moalboal");
                    Console.WriteLine("2. Cebu City to Oslob");
                    Console.WriteLine("3. Cebu City to Pinamungajan");
                    Console.Write("Enter option: ");
                    choices = Convert.ToInt32(Console.ReadLine());

                    Destination destination = new Destination(name, address, email, contactNumber);

                    switch (choices)
                    {
                        case 1:
                            destination.Moalboal(tickets);

                            Console.WriteLine("Confirm this booking details? (y/n): ");
                            Console.WriteLine("Enter option: ");
                            confirm = Convert.ToChar(Console.ReadLine());

                            if (confirm == 'y' || confirm == 'Y')
                            {
                                Console.WriteLine("\nBooking Confirmed!");
                                Console.WriteLine("Thank you for booking with us.");
                                Console.WriteLine("Confirmation message will be sent shortly through your email or contact number.");
                                Console.WriteLine("Ready up your onsite payment. Just show your ticket confirmation");
                            }
                            else
                            {
                                Console.WriteLine("\nBooking Cancelled!");
                                Console.WriteLine("Thank you for visiting us.");
                            }
                            break;

                        case 2:
                            destination.Oslob(tickets);

                            Console.WriteLine("Confirm this booking details? (y/n): ");
                            Console.WriteLine("Enter option: ");
                            confirm = Convert.ToChar(Console.ReadLine());

                            if (confirm == 'y' || confirm == 'Y')
                            {
                                Console.WriteLine("\nBooking Confirmed!");
                                Console.WriteLine("Thank you for booking with us.");
                                Console.WriteLine("Confirmation message will be sent shortly through your email or contact number.");
                                Console.WriteLine("Ready up your onsite payment. Just show your ticket confirmation");
                            }
                            else
                            {
                                Console.WriteLine("\nBooking Cancelled!");
                                Console.WriteLine("Thank you for visiting us.");
                            }

                            break;

                        case 3:
                            destination.Pinamungajan(tickets);

                            Console.WriteLine("Confirm this booking details? (y/n): ");
                            Console.WriteLine("Enter option: ");
                            confirm = Convert.ToChar(Console.ReadLine());

                            if (confirm == 'y' || confirm == 'Y')
                            {
                                Console.WriteLine("\nBooking Confirmed!");
                                Console.WriteLine("Thank you for booking with us.");
                                Console.WriteLine("Confirmation message will be sent shortly through your email or contact number.");
                                Console.WriteLine("Ready up your onsite payment. Just show your ticket confirmation");
                            }
                            else
                            {
                                Console.WriteLine("\nBooking Cancelled!");
                                Console.WriteLine("Thank you for visiting us.");
                            }

                            break;

                        default:
                            Console.WriteLine("Enter the right choice available above.");
                            break;

                    }
                }
            }

            catch (FormatException)
            {
                Console.WriteLine("\n!  !   !   !   !   !   !   !   !   !   !   !   !   !   !   !   !   !");
                Console.WriteLine("Please enter the blanks according to what is asked. Please try again.");
                Console.WriteLine("!  !   !   !   !   !   !   !   !   !   !   !   !   !   !   !   !   !");
            }
            Console.ReadKey();

        }

       
        internal class Destination
        {
            private string name;
            private string address;
            private protected string email;
            private protected string contactNumber;
            private double tickets;

            internal Destination(string name, string address, string email, string contactNumber)
            {
                this.name = name;
                this.address = address;
                this.email = email;
                this.contactNumber = contactNumber;
            }
            internal void Moalboal(double tickets)
            {
                this.tickets = tickets;

                double price = 150.00;
                double total = tickets * price;

                Console.WriteLine("\nBooking Details");
                Console.WriteLine($"Name: {this.name}");
                Console.WriteLine($"Address: {this.address}");
                Console.WriteLine("Booking Trip: Cebu City to Moalboal");
                Console.WriteLine($"Price (each): PHP {price}");
                Console.WriteLine($"Number of tickets: {this.tickets} ticket/s");
                Console.WriteLine($"Total Price: PHP " + Math.Round(total, 2));
            }

            internal void Oslob (double tickets)
            {
                this.tickets = tickets;

                double price = 170.00;
                double total = tickets * price;

                Console.WriteLine("\nBooking Details");
                Console.WriteLine($"Name: {this.name}");
                Console.WriteLine($"Address: {this.address}");
                Console.WriteLine("Booking Trip: Cebu City to Oslob");
                Console.WriteLine($"Price (each): PHP {price}");
                Console.WriteLine($"Number of tickets: {this.tickets} ticket/s");
                Console.WriteLine($"Total Price: PHP " + Math.Round(total, 2));
            }

            internal void Pinamungajan (double tickets)
            {
                this.tickets = tickets;

                double price = 190.00;
                double total = tickets * price;

                Console.WriteLine("\nBooking Details");
                Console.WriteLine($"Name: {this.name}");
                Console.WriteLine($"Address: {this.address}");
                Console.WriteLine("Booking Trip: Cebu City to Pinamungajan");
                Console.WriteLine($"Price (each): PHP {price}");
                Console.WriteLine($"Number of tickets: {this.tickets} ticket/s");
                Console.WriteLine($"Total Price: PHP " + Math.Round(total, 2));
            }

        }
    }
}
