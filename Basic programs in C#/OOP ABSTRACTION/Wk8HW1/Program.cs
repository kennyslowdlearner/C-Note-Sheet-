using System;
using System.Runtime.CompilerServices;

namespace Wk8Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {

                char option;

                do
                {

                    Console.WriteLine("Surface Calculator");
                    Console.WriteLine();

                    Console.Write("Enter width (meters): ");
                    double width = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Enter height (meters): ");
                    double height = Convert.ToDouble(Console.ReadLine());

                    Shape[] shape = { new Triangle(width, height), new Rectangle(width, height), new Circle(width, height) };

                    for (int ctr = 0; ctr < shape.Length; ctr++)
                    {
                        shape[ctr].CalculateSurface();
                    }

                    Console.Write("\nDo you want to try again? (y/n): ");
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

    abstract class Shape
    {
        protected double width, height;

        public Shape(double width, double height)
        {
            this.width = width;
            this.height = height;
        }
        internal abstract void CalculateSurface();
    }

    class Triangle: Shape
    {
        internal double triaCalculate;
        private double width, height;

        public Triangle(double width, double height) : base(width, height) 
        {
            this.width = width;
            this.height = height;
        }
        internal override void CalculateSurface()
        {
            triaCalculate = (this.width * this.height) / 2;
            Console.WriteLine("Calculated surface area of the triangle is " + Math.Round(this.triaCalculate, 2) + " meters.");
        }
    }

    class Rectangle : Shape
    {
        internal double recCalculate;
        private double width, height;

        public Rectangle (double width, double height) : base (width, height)
        {
            this.width = width;
            this.height = height;
        }

        internal override void CalculateSurface()
        {
            recCalculate = (this.width * this.height);
            Console.WriteLine($"Calculated surface area of the rectangle is " + Math.Round(this.recCalculate, 2) + " meters.");
        }
    }

    class Circle : Shape
    {
        internal double circArea;
        private double radius;

        public Circle (double width, double height) : base (width, height)
        {
            this.radius = height;
        }

        internal override void CalculateSurface()
        {
            circArea = Math.PI * Math.Pow(this.radius, 2);
            Console.WriteLine($"Calculated surface area of the circle is " + Math.Round(this.circArea, 2) + " meters.");
        }
    }
}
