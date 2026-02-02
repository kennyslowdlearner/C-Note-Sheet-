using System;

namespace Week2Act1
{
    class Reverse
    {
        static void Main()
        {
            int iterate;
            Console.WriteLine("Number Reversing Activity");
            Console.Write("How many numbers would you like to store in an array?: ");
            iterate = int.Parse(Console.ReadLine());

            int[] arrayNum = new int[iterate];

            try
            {
                Console.WriteLine("Input 3 elements in the array: ");
                for (int a = 0; a < arrayNum.Length; a++)
                {
                    Console.Write($"Element {a + 1}: ");
                    arrayNum[a] = int.Parse(Console.ReadLine());
                }

                Console.Write("Original values of array: ");
                foreach (int orig in arrayNum)
                {
                    Console.Write(orig + " ");
                }

                int temp;
                for (int b = 0, c = iterate - 1; b < c; b++, c--)
                {
                    temp = arrayNum[b];
                    arrayNum[b] = arrayNum[c];
                    arrayNum[c] = temp;
                }

                Console.WriteLine("\nReverse order: ");
                foreach (int reverse in arrayNum)
                {
                    Console.Write(reverse + " ");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("ERROR. Make sure to enter number within a specific number of inputs you preferred. ");
                Console.WriteLine("Try again.");
            }

            Console.ReadKey();
        }
    }
}