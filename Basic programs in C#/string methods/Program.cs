using System;

namespace stringMethods
{
    class Program
    {
        static void Main(string[] args) 
        {
            string firstName = "Miming Meow";
            string phoneNumber = "0912-345-6789";

            firstName = firstName.ToUpper(); // -> converts string to ALLCAPS
            firstName = firstName.ToLower(); // -> converts string to all lowercase

            phoneNumber = phoneNumber.Replace("-", "="); // -> replaces character from - to =

            string username = firstName.Insert(0, "Cutie "); // -> inserts word base on index starting from 0 of the string
            string fWord = firstName.Substring(0, 6); // -> extracts the first word using index starting from 0 and its number of letters
            string lWord = firstName.Substring(7, 4); // -> extracts the second word using index starting from 7 and its number of letters

            Console.WriteLine("Output: " + firstName); // -> concatenation 
            Console.WriteLine("Number of word: " + (firstName.Length));
            // Console.WriteLine("Output: " + phoneNumber);

            Console.ReadKey();

        }
    }
}