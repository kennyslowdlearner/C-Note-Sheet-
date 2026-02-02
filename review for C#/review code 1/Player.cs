using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace review_code_1
{
    internal class Player
    {
        private protected string fullName { get; set; }
        private protected string eMail { get; set; }
        private protected string userName { get; set; }
        internal Player(string fullname, string eMail, string userName)
        {
            this.fullName = fullname;
            this.eMail = eMail;
            this.userName = userName;
        }
    }

    internal class PlayerManager 
    {
        private protected List<Player> allPlayers { get; set; }

        internal PlayerManager() 
        {
            this.allPlayers = new List<Player>();
        }
        internal PlayerManager(List<Player> players)
        {
            this.allPlayers = players;
        }


    }
}
