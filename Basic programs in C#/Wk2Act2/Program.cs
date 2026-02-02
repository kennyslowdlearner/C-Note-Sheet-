using System;

namespace SumandAve
{
    class arrayCalculation
    {
        static void Main()
        {
            int iterate;

            Console.WriteLine("Sum and Average Calculator");
            Console.Write("How many numbers would you like to store in an array?: ");
            iterate = int.Parse(Console.ReadLine());
            int[] arraySize = new int[iterate];

            try
            {
                Console.WriteLine($"Input {iterate} elements in the array: ");
                for (int z = 0; z < arraySize.Length; z++)
                {
                    arraySize[z] = int.Parse(Console.ReadLine());
                }

                Console.Write("\nElements of the array: ");
                foreach (int a in arraySize)
                {
                    Console.Write(a + " ");
                }

                int sum = 0;
                float average = 0;

                for (int y = 0; y < arraySize.Length; y++)
                {
                    sum += arraySize[y];
                }

                average = (float)sum / arraySize.Length;

                Console.WriteLine("\nSum = " + sum);
                Console.WriteLine("Average = " + average.ToString("F3"));
            }
            catch (FormatException)
            {
                Console.WriteLine("ERROR. Make sure to enter NUMERIC VALUES or hit ENTER after inputting a certain value.");
                Console.WriteLine("Try again.");
            }
            

            Console.ReadKey();

        }
    }
}