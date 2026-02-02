using System;
using System.Threading;

namespace TimeNow
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine(DateTime.Now.ToString("hh:mm:ss"));
                Thread.Sleep(1000); 
            }
        }
    }
}