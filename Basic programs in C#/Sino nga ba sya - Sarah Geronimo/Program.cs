using System;
using System.Threading;

namespace SinoNgaBaSya
{
    class Program
    {
        static void Main()
        {

         

            string[] lyrics =
            {
                "'Di ko inisip na mawawala ka pa",
                "Akala ko'y pang-habang buhay na kapiling ka",
                "Lahat na yata binigay para sa 'yo",
                "Ngunit parang may pagkukulang pa ako",
                "\n",
                "Sino nga ba siya sa puso mo",
                "At kaya mong saktan ang tulad ko?",
                "Gayong lahat-lahat ng akin",
                "At pag-ibig ay binigay sa'yo",
                "Sino nga ba siya't iniwan mo?",
                "Iniwan mong bigo ang tulad ko",
                "May pagkukulang ba ako't",
                "Nagagawang saktan ang puso ko?"
            };

            for (int a = 0; a < 5; a++)
            {
                Console.WriteLine(lyrics[a]);
                Thread.Sleep(6000); 
            }

            for (int b = 5; b < lyrics.Length; b++)
            {
                Console.WriteLine(lyrics[b]);
                Thread.Sleep(4000);
            }

            Console.ReadKey();
        }
    }
}