using System;

namespace practice1Hypotenuse
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Practice 1: Calculating Hypotenuse using classes\n");
            Console.Write("Enter the length of the opposite side (meters): ");
            double opposite = double.Parse(Console.ReadLine());
            Console.Write("Enter the length of the adjacent side (meters): ");
            double adjacent = double.Parse(Console.ReadLine());

            Triangle triangle = new Triangle(opposite, adjacent);

            triangle.Hypotenuse();

            Console.ReadKey();
        }
    }

    public class Triangle
    {
        private double opposite;
        private double adjacent;

        //properties
        public double Opposite
        {
            get
            {
                return this.opposite;
            }

            set
            {
                this.opposite = value;
            }
        }

        public double Adjacent
        {
            get
            {
                return this.adjacent;
            }

            set
            {
                this.adjacent = value;
            }
        }

        public Triangle(double opposite, double adjacent)
        {
            this.opposite = opposite;
            this.adjacent = adjacent;
        }

        public void Hypotenuse()
        {
            double hypotenuse;

            hypotenuse = Math.Sqrt((opposite * opposite) + (adjacent * adjacent));
            Console.WriteLine("The length of the hypotenuse is: " + Math.Round(hypotenuse, 4) + " meters.");
        }
    }
}
