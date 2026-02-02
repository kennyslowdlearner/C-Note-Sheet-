using System;

namespace Summation
{
    class CalculationSum
    {
        static void Main()
        {
            int sum = 0;
            Console.WriteLine("Summation Notation");
            Console.Write("Enter the number of digits to calculate: ");
            int toIterate = int.Parse(Console.ReadLine());

            int[] arraySum = new int[toIterate];
            Console.Write($"Enter {toIterate} values in the program: ");

            for (int b = 0; b < toIterate; b++)
            {
                arraySum[b] = Convert.ToInt32(Console.ReadLine());
                sum += arraySum[b];
            }

            Console.Write("Numbers entered: ");
            foreach (int z in arraySum)
            {
                Console.Write(z + " ");
            }
            Console.WriteLine("\nThe sum of the number inputted: " + sum);
            Console.ReadKey();
        }
    }
}
