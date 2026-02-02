using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;

namespace my_Own_CRUD_Field__UPDATE_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("my Own CRUD FIELD [UPDATE]");
            Console.WriteLine();

            string docLocation = ("Y:\\second year college\\FIRST SEM Aug 7, 2025\\CPE 261\\CRUD Location for C#\\My Own CRUD Field WRITE.txt");

            Editor editor = new Editor();

            try
            {
                editor.editor(docLocation);

                Console.WriteLine($"Successfully updated at file location : {docLocation}");
            }

            catch (Exception ex)
            {
                Console.WriteLine("Unable to save the updated text. Text saved in memory not in the file :<.");
            }

            
        }
    }

    internal class Editor
    {
        internal void editor(string filePath)
        {
            string originalLocation = filePath;

            //StreamWriter docLocation = new StreamWriter("Y:\\second year college\\FIRST SEM Aug 7, 2025\\CPE 261\\CRUD Location for C#\\My Own CRUD Field WRITE.txt");

            Console.WriteLine("Edit text to update: ");
            string editedText = Console.ReadLine();

           // File.AppendAllText(originalLocation, editedText + Environment.NewLine)

            using (StreamWriter edit = File.AppendText(originalLocation))
            {
                edit.WriteLine(editedText);
            }

        }
        
    }
}
