using System;
using System.Globalization;

namespace project1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("INHERITANCE Project 1\n");
            Console.WriteLine("Choose type of vehicle: ");
            Console.WriteLine("1. Car");
            Console.WriteLine("2. Motorcycle");
            Console.WriteLine("3. Truck");
            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine();

            Console.Write("\nEnter vehicle model: ");
            string modelCar = Console.ReadLine();
            Console.Write("Enter vehicle brand: ");
            string brandCar = Console.ReadLine();
            Console.Write("Enter vehicle year: ");
            int yearCar = int.Parse(Console.ReadLine());

            Vehicle vehicle = new Vehicle(modelCar, brandCar, yearCar);
            Car car = new Car(modelCar, brandCar, yearCar);
            Motorcycle motorcycle = new Motorcycle(modelCar, brandCar, yearCar);
            Truck truck = new Truck(modelCar, brandCar, yearCar);

            if (choice == "car" || choice == "CAR" || choice == "Car")
                car.startEngine();
            if (choice == "motorcycle" || choice == "MOTORCYCLE" || choice == "Motorcycle")
                motorcycle.startEngine();
            if (choice == "truck" || choice == "TRUCK" || choice == "Truck")
                truck.startEngine();
        }
    }

    class Vehicle
    {
        public string Model;
        public string Brand;
        public int Year;

        public Vehicle( string modelCar, string brandCar, int yearCar)
        {
            Model = modelCar;
            Brand = brandCar;
            Year = yearCar;
        }

        public virtual void startEngine()
        {
            Console.WriteLine("The vehicle engine starts.");
        }

        public void displayInfo()
        {
            Console.WriteLine("\nVehicle Details:");
            Console.WriteLine($"Model: {Model} || Brand: {Brand} || Year: {Year}");
        }
    }

    class Car : Vehicle
    {
        public Car(string modelCar, string brandCar, int yearCar) : base(modelCar, brandCar, yearCar) { }
        public override void startEngine()
        {
            displayInfo();
            Console.WriteLine("The car engine starts with a key or button");
        }
    }

    class Motorcycle : Vehicle
    {
        public Motorcycle(string modelCar, string brandCar, int yearCar) : base(modelCar, brandCar, yearCar) { }
        public override void startEngine()
        {
            displayInfo();
            Console.WriteLine("The motorcycle engine starts with a kick or button.");
        }
    }

    class Truck : Vehicle
    {
        public Truck(string modelCar, string brandCar, int yearCar) : base(modelCar, brandCar, yearCar) { }
        public override void startEngine()
        {
            {
                displayInfo();
                Console.WriteLine("The truck engine roars to life");
            }
        }
    }
}
