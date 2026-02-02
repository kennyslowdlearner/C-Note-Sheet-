using System;

namespace Sports_Registration_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice, choice2;
            string teamName;

            do
            {
                Console.WriteLine("\t\t\tGENERAL SPORTS REGISTRATION SYSTEM");

                Console.WriteLine("1. Register Team");
                Console.WriteLine("2. Registered Teams");
                Console.Write("Enter option: ");

                choice = Convert.ToInt32(Console.ReadLine());

                Teams team = new FirstStep();
                lastStep titan = new lastStep();
                DisplayTeams display = new DisplayTeams();
                switch (choice)
                {
                    case 1:
                        Console.Write(":: Enter team name: ");
                        teamName = Console.ReadLine();

                        team.Registration(teamName);
                        titan.FinalRegistration(teamName);
                        titan.Congratulate();
                        break;
                    case 2:
                        display.showDetails();
                        break;

                    default:
                        break;
                }

                Console.Write("Want to continue? (y/n): ");
                choice2 = Convert.ToChar(Console.ReadLine());

            } while (choice2 == 'y' || choice2 == 'Y');

        }
    }

    abstract class Teams
    {
        /*private protected string teamName;

        public Teams (string teamName)
        {
            this.teamName = teamName;
        }

        public string TeamName
        {
            get { return teamName; }
            set { teamName = value; }
        }*/

        internal abstract void Registration(string teamName);
    }

    internal class FirstStep : Teams
    {
        internal protected string name;
        internal protected int members, teamNumber;
        //public FirstStep(string teamName) : base (teamName) { }

        internal override void Registration(string teamName)
        {
            Console.Write("Enter name of the team captain: ");
            name = Console.ReadLine();
            Console.Write("Enter number of team members (total): ");
            members = Convert.ToInt32(Console.ReadLine());
            Console.Write("Team Number: ");
            teamNumber = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\nVERIFICATION STEP 1: ");
            Console.WriteLine($"Team Name: {name}");
            Console.WriteLine($"Number of team member: {members}");
            Console.WriteLine($"Dedicated team number: {teamNumber}");
        }
    }

    interface firstMotive
    {
        void Congratulate();
        void showDetails();
    }
    internal class lastStep : FirstStep, firstMotive
    {
        internal protected long leadNumber;
        internal protected string stationCode, teamName;
        //public lastStep(string teamName) : base(teamName) { }

        internal void FinalRegistration(string teamName)
        {
            Console.Write("\nEnter lead number given: ");
            leadNumber = Convert.ToInt64(Console.ReadLine());
            Console.Write("Enter dedicated station code: ");
            stationCode = Console.ReadLine();

            Console.WriteLine("\nVERIFICATION FINAL STEP: ");
            Console.WriteLine($"Lead Number: {leadNumber}");
            Console.WriteLine($"Station Code: {stationCode}");
        }

        public void Congratulate()
        {
            Console.WriteLine("\nCONGRATULATIONS! Your team has been registered successfully.");
        }

        public virtual void showDetails()
        {

            DisplayTeams display = new DisplayTeams();
            display.showDetails();
        }
    }

    internal class  DisplayTeams : lastStep, firstMotive
    {
        //public DisplayTeams(string teamName) : base(teamName) { }

        public override void showDetails()
        {
            Console.WriteLine("\n\nREGISTERED TEAM:");
            Console.WriteLine($"Team name: {this.teamName}");
            Console.WriteLine($"Team captain: {name}");
            Console.WriteLine($"No. of members: {members}");
            Console.WriteLine($"Team No. : {teamNumber}");
            Console.WriteLine($"Lead No. : {leadNumber}");
            Console.WriteLine($"Station Code: {stationCode}");
        }
    }
}
