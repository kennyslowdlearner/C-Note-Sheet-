using System;

namespace my_Own_CRUD_Field__DELETE_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("my Own CRUD Field [DELETE]");

            string filename = ("Y:\\second year college\\FIRST SEM Aug 7, 2025\\CPE 261\\CRUD Location for C#\\For Delete.txt");
            Console.WriteLine($"Press 1 to delete this file: {filename}");
            Console.Write("Enter here: ");
            int one = Convert.ToInt32(Console.ReadLine());

            DeleteFile fileDelete = new DeleteFile();

            try
            {
                if (one == 1)
                {
                    fileDelete.delete(filename);
                }
                else
                    Console.WriteLine("Try again.");
            }

            catch (FormatException)
            {
                Console.WriteLine("Failed to delete file.");
            }

        }
    }

    internal class DeleteFile
    {
        internal void delete(string filename)
        {
            File.Delete(filename);
            Console.WriteLine("File is deleted successfully.");
        }
    }


}
