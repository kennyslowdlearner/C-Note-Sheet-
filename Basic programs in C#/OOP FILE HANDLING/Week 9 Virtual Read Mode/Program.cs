using System;
using System.IO;

namespace Week_9_Virtual_Read_Mode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("READ MODE");

            //class instantiation
            readFile readers = new readFile();

            try
            {
                //calls the class ContentRead().
                readers.ContentRead();
                Console.WriteLine("Successfully read.");
            }

            catch (Exception ex)
            {
                Console.WriteLine("Failed to read file.");
            }
                       
        }
    }

    internal class readFile
    {
        internal void ContentRead()
        {
            //StreamReader(a class) allows to open the file. true is a parameter that means to detect the file’s encoding automatically if there’s a byte order mark (BOM). It’s not about appending like in StreamWriter.
            StreamReader scan = new StreamReader("Y:\\second year college\\FIRST SEM Aug 7, 2025\\CPE 261\\CRUD Location for C#\\Week 9 CRUD Test Field.txt", true);

            Console.WriteLine("Contents: ");

            //this line is where the reading cursor starts. scan.BaseStream gives access to the underlying stream.
            scan.BaseStream.Seek(0, SeekOrigin.Begin);

            string line;
            line = scan.ReadLine();


            //checks if the line is not null. if it is, then it will stop to operate;
            while (line != null)
            {
                Console.WriteLine(line);
                line = scan.ReadLine();
            }

            Console.ReadLine();

            //closes the current StreamReader object and its associate.
            scan.Close();
        }
    }
}
