using System;
using System.Xml.Schema;
using System.IO;

namespace my_Own_CRUD_Field__READ_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("my Own CRUD FIELD [READ]");

            viewDocs openFile = new viewDocs();
            try
            {
                openFile.readDocs();

                Console.WriteLine("Successfully scanned the file!");
            }

            catch (FormatException)
            {
                Console.WriteLine("Sorry, try again later.");
            }
        }
    }

    internal class viewDocs
    {
        internal void readDocs()
        {
            StreamReader viewDocument = new StreamReader("Y:\\second year college\\FIRST SEM Aug 7, 2025\\CPE 261\\CRUD Location for C#\\My Own CRUD Field WRITE.txt", true);

            viewDocument.BaseStream.Seek(0, SeekOrigin.Begin);

            string line;
            line = viewDocument.ReadLine();

            while (line != null)
            {
                Console.WriteLine(line);
                line = viewDocument.ReadLine();
            }

            Console.ReadKey();
            viewDocument.Close();
        }
    }
}
