namespace timeBlocks
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("TIME BLOCKS PROTOTYPE");
            Console.WriteLine("1. Add Time Block");
            Console.Write("Enter choice:");
            int choice = int.Parse(Console.ReadLine());    

            if (choice == 1)
            {
                Console.Write("Quantity: ");
                int size = int.Parse(Console.ReadLine());

                string[] name = new string[size];
                string[] timeStart = new string[size];
                string[] timeEnd = new string[size];
                string[] status = new string[size];

                for (int a = 0; a < size; a++)
                {
                    Console.WriteLine($"\nPerson {a + 1}  : ");
                    Console.Write("Enter fullname: ");
                    name[a] = Console.ReadLine();
                    Console.Write("Time In: ");
                    timeStart[a] = Console.ReadLine();
                    Console.Write("Time Out: ");
                    timeEnd[a] = Console.ReadLine();
                    Console.Write("Status: ");
                    status[a] = Console.ReadLine();
                    Console.WriteLine("\n");
                }

                Console.WriteLine("\nNAME                    | TIME IN            |TIME OUT              |STATUS");
                Console.WriteLine("------------------------------------------------------------------------------");
                for (int b = 0; b < size; b++)
                {
                    Console.WriteLine($"{name[b], -24} {timeStart[b], -18} {timeEnd[b], -20} {status[b], -21}");
                }

                Console.ReadKey();
            }
        }
    }
}
