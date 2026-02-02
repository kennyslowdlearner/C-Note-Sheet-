using System.Transactions;

namespace review_code_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Player Configuration");
            Console.WriteLine("1. Add Player");
            Console.WriteLine("2. View Players");
            Console.Write("Enter Option: ");
            int option = Convert.ToInt32(Console.ReadLine());

            switch (option)
            {
                case 1:

                    string fullName, userName, eMail;

                    List<Player> players = new List<Player> ();

                    Console.Write("Enter number of Players: ");
                    int numberOfPlayers = Convert.ToInt32(Console.ReadLine());

                    for (int i = 1; i <= numberOfPlayers; i++)
                    {
                        Console.WriteLine($"\nAdd Player {i}:");
                        Console.Write("Enter full name: ");
                        fullName = Console.ReadLine();
                        Console.Write("Enter working email: ");
                        eMail = Console.ReadLine();
                        Console.Write("Enter username: ");
                        userName = Console.ReadLine();

                        Player player = new Player(fullName, eMail, userName);

                        players.Add(player);
                    }

                    PlayerManager playerManager = new PlayerManager(players);

                    break;

                case 2:

                    break;

                default:

                    break;

            }
        }
    }
}
