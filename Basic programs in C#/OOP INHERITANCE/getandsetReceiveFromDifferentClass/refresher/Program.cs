using System;

namespace refresher
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name, book, codeName, secretNote;

            try
            {
                Console.WriteLine("REFRESHER AHHHHH");
                Console.Write("Write name: ");
                name = Console.ReadLine();
                Console.Write("Enter book: ");
                book = Console.ReadLine();
                Console.Write("Enter code name: ");
                codeName = Console.ReadLine();
                Console.Write("Secret note: ");
                secretNote = Console.ReadLine();


                Info info = new Info(name, book, codeName, secretNote);
                subInfo sub = new subInfo(name, book, codeName, secretNote);
                discreet discreet = new discreet(name, book, codeName, secretNote);

                Console.WriteLine("Select below:");
                Console.WriteLine("1. Result");
                Console.WriteLine("2. Real Information");
                Console.WriteLine("3. Real info with secret note");
                Console.Write("Enter option here: ");
                int option = Convert.ToInt32(Console.ReadLine());

               
                    switch (option)
                    {
                        case 1:
                            info.process();
                            break;

                        case 2:
                            sub.Reveal();
                            break;

                        case 3:
                            discreet.Reveal();
                            break;

                        default:
                            Console.WriteLine("Please enter a valid response!");
                            break;
                    }
                
                Console.ReadKey();

            }
            catch (Exception e)
            {
                Console.WriteLine("Enter a valid response! Try again.");
            }
        }
    }

    class Info
    {
        private string name;
        private string book;
        private string codeName;
        private string secretNote;


        public Info (string name, string book, string codeName, string secretNote)
        {
            this.name = name;
            this.book = book;
            this.codeName = codeName;
            this.secretNote = secretNote;
        }
        public string nameInfo
        {
            get { return this.name; }
            set { this.name = value; }
        }

        public string bookInfo
        {
            get { return this.book; }
            set { this.book = value; }
        }

        public string codeNameInfo
        {
            get { return this.codeName; }
            set { this.codeName = value; }
        }

        public string SECRETNOTE
        {
            get { return this.secretNote; }
            set { this.secretNote = value; }
        }

        internal void process()
        {
            Console.WriteLine("\nResult");
            Console.WriteLine($"Code name: {this.codeName}");
            Console.WriteLine($"Book borrowed: {this.book}");
        }
    }

    class subInfo : Info
    {
        public subInfo (string name, string book, string codeName, string secretNote) : base (name, book, codeName, secretNote) { }// constructor

        internal virtual void Reveal()
        {
            Console.WriteLine("Real name: " + nameInfo); // this is how u receive a return type in get/set
            Console.WriteLine("Real book: " + bookInfo); // this is how u receive a return type in get/set
            Console.WriteLine("Real code name: " + codeNameInfo); // this is how u receive a return type in get/set
        }
    }

    internal class discreet : subInfo
    {
        public discreet (string name, string book, string codeName, string secretNote) : base (name, book, codeName, secretNote) { }
        internal override void Reveal()
        {
            base.Reveal();
            Console.WriteLine("Hidden secret code: " + SECRETNOTE); // this is how u use the return in get/set
        }
    }
}


