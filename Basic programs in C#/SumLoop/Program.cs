using System;

namespace SumEvenPlus
{
    class Program
    {
        static void Main()
        {
            int nums, even = 0;
            Console.WriteLine("Practice Activity");
            Console.Write("Input number of integers: ");
            nums = int.Parse(Console.ReadLine());
         

            for ( int a = 1; a <= nums; a++)
            {
                Console.Write($"Integer {a}: ");
                int number = int.Parse(Console.ReadLine());

                if (number % 2 == 0)
                {
                    even += number;
                }
            }

            Console.WriteLine("Sum of Even numbers: " + even);

            Console.ReadLine();

        }
    }
    
        
}
