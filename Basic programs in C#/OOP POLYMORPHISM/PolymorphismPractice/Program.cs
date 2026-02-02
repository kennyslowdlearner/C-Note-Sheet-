using System;

namespace PolymorphismPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;

            Console.WriteLine("Geometric Calculator\n");
            Console.WriteLine("Please select: ");
            Console.WriteLine("1. Cube");
            Console.WriteLine("2. Cone");
            Console.WriteLine("3. Sphere");
            Console.Write("Enter selection: ");
            choice = Convert.ToInt32(Console.ReadLine());

            Shape shape = new Shape();

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter the measurement in meters: ");
                    double measurementCube = double.Parse(Console.ReadLine());

                    shape.multiply(measurementCube);

                    break;

                case 2:
                    Console.WriteLine("Enter the radius in meters: ");
                    double radiusCone = double.Parse(Console.ReadLine());

                    Console.WriteLine("Enter the height in meters: ");
                    double heightCone = double.Parse(Console.ReadLine());

                    shape.multiply(radiusCone, heightCone);

                    break;

                case 3:
                    Console.WriteLine("Enter the radius in meters: ");
                    double radiusSphere = double.Parse(Console.ReadLine());

                    shape.multiply(radiusSphere, 1, 1);

                    break;

                default:

                    break;
            }

        }
    }

    internal class Shape
    {
        internal void multiply(double measurementCube)
        {
            double numberCube = measurementCube;
            double calculate = 0;

            calculate = Math.Pow(numberCube, 3);

            Console.WriteLine($"The area of the cube based on the given measurement (m) is: {Math.Round(calculate, 2)} cubic meters");

        }

        internal void multiply(double radiusCone, double heightCone)
        {
            double rad = radiusCone;
            double ht = heightCone;
            double calculate = 0;

            calculate = 1 / 3 * Math.PI * Math.Pow(rad, 2) * ht;

            Console.WriteLine($"The area of the cone based on the given measurement (m) is: {Math.Round(calculate, 2)} cubic meters");
        }

        internal void multiply(double radiusSphere, double one, double two)
        {
            double rad = radiusSphere;
            double calculate = 0;

            calculate = 4 / 3 * Math.PI * Math.Pow(rad, 3) * one * two;

            Console.WriteLine($"The area of the sphere based on the given measurement (m) is: {Math.Round(calculate, 2)} cubic meters");
        }
    }
}
