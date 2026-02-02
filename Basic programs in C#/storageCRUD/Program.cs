//need refinements :>

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CRUD
{
    class Program
    {
        static string filePath = "data.json";
        static List<string> data = new List<string>();
        static List<string> DeadLine = new List<string>();
        static List<string> Status = new List<string>();

        static void Main(string[] args)
        {
            DataLoad();

            while (true)
            {
                Console.WriteLine("STORAGE CRUD");
                Console.WriteLine("1. Create New");
                Console.WriteLine("2. Read or View");
                Console.WriteLine("3. Update or Edit");
                Console.WriteLine("4. Delete or Remove");
                Console.WriteLine("5. Exit");
                Console.Write("Choose: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        CreateNew();
                        break;
                    case 2:
                        ReadData();
                        break;
                    case 3:
                        UpdateData();
                        break;
                    case 4:
                        DeleteData();
                        break;
                    case 5:
                        SaveData();
                        return;
                    default:
                        Console.WriteLine("ENTER A VALID CHOICE!");
                        break;
                }
            }
        }

        static void CreateNew()
        {
            Console.Write("Enter task: ");
            string task = Console.ReadLine();
            data.Add(task);

            Console.Write("Enter deadline: ");
            string deadline = Console.ReadLine();
            DeadLine.Add(deadline);

            Console.Write("Enter Status: ");
            string stats = Console.ReadLine();
            Status.Add(stats);

            SaveData();
        }

        static void ReadData()
        {
            Console.WriteLine("\nTasks:                   Deadline:                   Status:                   ");
            Console.WriteLine("---------------------------------------------------------------------------------");
            for (int a = 0; a < data.Count; a++)
            {
                Console.WriteLine($"{data[a],-10} {DeadLine[a],-10} {Status[a],-10}");
            }
        }

        static void UpdateData()
        {
            ReadData();
            Console.Write("Enter item number to update : ");
            int index = Convert.ToInt32(Console.ReadLine()) - 1;
            if (index >= 0 && index < data.Count)
            {
                Console.Write("Enter new task: ");
                string newTask = Console.ReadLine();
                data[index] = newTask;

                Console.Write("Enter new deadline: ");
                string newDeadline = Console.ReadLine();
                DeadLine[index] = newDeadline;

                Console.Write("Enter updated status: ");
                string newStatus = Console.ReadLine();
                Status[index] = newStatus;

                SaveData();
            }
        }

        static void DeleteData()
        {
            ReadData();
            Console.Write("Enter item number to delete: ");
            int indDelete = Convert.ToInt32(Console.ReadLine()) - 1;
            if (indDelete >= 0 && indDelete < data.Count)
            {
                data.RemoveAt(indDelete);
                DeadLine.RemoveAt(indDelete);
                Status.RemoveAt(indDelete);
                SaveData();
            }
        }

        static void SaveData()
        {
            // ❗ Right now you overwrite the same file 3 times.
            // Better: save all lists into ONE object and serialize that.
            var combined = new { data, DeadLine, Status };
            File.WriteAllText(filePath, JsonSerializer.Serialize(combined));
        }

        static void DataLoad()
        {
            if (File.Exists(filePath)) 
            { 
                string dataJSON = File.ReadAllText(filePath); data = JsonSerializer.Deserialize<List<string>>(dataJSON) ?? new List<string>(); 
            }
        }
    }
}
