using System;

namespace my_Own_CRUD_Field__WRITE_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("My Own CRUD FIELD [WRITE]");

            string docLocation = ("Y:\\second year college\\FIRST SEM Aug 7, 2025\\CPE 261\\CRUD Location for C#\\My Own CRUD Field WRITE.txt");
            typeInfo information = new typeInfo();

            try
            {
                information.Data(docLocation);

                Console.WriteLine($"Succesfully saved through the file. Filepath: {docLocation}");
            }

            catch (FormatException)
            {
                Console.WriteLine("Sorry, text inputted was not saved to the local file.");
            }

        }
    }

    internal class typeInfo
    {
        internal void Data(string docLocation)
        {
            StreamWriter encode = new StreamWriter("Y:\\second year college\\FIRST SEM Aug 7, 2025\\CPE 261\\CRUD Location for C#\\My Own CRUD Field WRITE.txt", true);

            string text;
            Console.Write("Enter lines to add to the file: ");
            int numberOfLines = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter new text to input to the file: ");
            for (int a = 1; a <= numberOfLines; a++)
            {
                text = Console.ReadLine();
                Console.WriteLine($"Counter: {a}");
                Console.WriteLine();

                encode.WriteLine(text);
            }
            
            encode.Flush();
            encode.Close();
        }
        
    }
}
