using System;

namespace MathClasses
{
    class Program
    {
        static void Main(string[] args)
        {
            double x = 3.852236;
            int y = 5;

            // double a = Math.Pow(x, 2);
            // double b = Math.Sqrt(x);
            // double c = Math.Round(x, 2);
            // double d = Math.Abs(x);
            // double e = Math.Ceiling(x);
            // double f = Math.Floor(x);
            // double g = Math.Max(x, y);
            double h = Math.Min(x, y);

            Console.WriteLine("Answer is " + h);

            Console.ReadKey();
        }
    }
}