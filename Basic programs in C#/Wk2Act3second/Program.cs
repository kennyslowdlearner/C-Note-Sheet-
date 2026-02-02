using System;

namespace sequence
{
    class ComputationLoops
    {
        static void Main()
        {
            double calc = 0, sum = 0;
            Console.WriteLine("Finite Summation of A Quadratic Sequence");
            Console.WriteLine("*Take note: (3a + 2) squared is the given function, where a is any given positive constant");
            Console.Write("\nEnter constant (a): ");
            int constant = int.Parse(Console.ReadLine());

            
                for (int a = 0; a <= constant; a++)
                {
                    calc = Math.Pow(((3 * a) + 2), 2);
                    sum += calc;
                }

                Console.Write("Sum = " + sum);
            
          
            Console.ReadKey();
        }
    }
}