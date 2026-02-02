using System;
using System.IO;
using Xceed.Words.NET;


namespace Week9VirtualClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("WRITE TEST FIELD");

            //file location (txt)
            string filePath = ("Y:\\second year college\\FIRST SEM Aug 7, 2025\\CPE 261\\CRUD Location for C#\\Week 9 CRUD Test Field.txt");

            //class instantiation
            WriteInFile typers = new WriteInFile();
            try
            {
                //calls the class Data() with parameters filePath
                typers.Data(filePath);

                Console.WriteLine("Text already saved in the file.");
                Console.WriteLine($"Saved successfully at :>>.");
            }
            
            catch (Exception ex)
            {
                Console.WriteLine("Unable to save in the file. Try again.");
            }
        }
    }

    internal class WriteInFile
    {
        internal void Data(string filePath)
        {
            //StreamWriter(a class) allows to open the file; false is used for replacing the previous, true creates new line saving the previous text.
            StreamWriter write = new StreamWriter("Y:\\second year college\\FIRST SEM Aug 7, 2025\\CPE 261\\CRUD Location for C#\\Week 9 CRUD Test Field.txt", true);
            Console.WriteLine("Enter text you want to enter in the file: ");
            string writing = Console.ReadLine();

            write.WriteLine(writing);
            write.Flush();
            write.Close();
         }
    }
}
