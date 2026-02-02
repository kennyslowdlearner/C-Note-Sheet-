using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace review_code_1
{
    internal class viewPlayer : PlayerManager
    {
        internal void viewPlayers()
        {
            Console.WriteLine("\nList of Players:");
            int count = 1;
            foreach (Player player in this.allPlayers)
            {
                Console.WriteLine($"\nPlayer {count}:");
                Console.WriteLine($"Full Name: {player.fullName}");
                Console.WriteLine($"Email: {player.eMail}");
                Console.WriteLine($"Username: {player.userName}");
                count++;
            }
        }
    }
}
