using System;

namespace Hello
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("PRACTICE PROGRAMS ONLY");
            Console.Write("Enter a message: ");
            int word = Console.ReadLine();
            Console.Write("Enter times to iterate: ");
            int numIterate = Convert.ToInt32(Console.ReadLine());


            try
            {
                for (int a = 1; a <= numIterate; a++)
                {
                    Console.WriteLine(word);
                }
            }
            catch
            {
                Console.WriteKey("Make sure everything is right.");
            }
            
        }
    }
}
