using System;
using System.IO;

namespace Namespace_Test_Sample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Testing");

            nameSpace test = new nameSpace();
            test.Greetings();

            testers test1 = new testers();
            test1.testMethod();

            goodBye test2 = new goodBye();
            test2.byeMethod();
        }
    }
}
