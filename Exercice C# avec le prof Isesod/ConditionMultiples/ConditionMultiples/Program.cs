using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConditionMultiples
{
    class Program
    {
        static void Main(string[] args)
        {
            double cote = 12.9;
            if (cote<=20 && cote>=18) 
            {
                Console.WriteLine("votre mention est A avec "+cote);
            }
            else if (cote <= 17.9 && cote >= 16)
            {
                Console.WriteLine("votre mention est B avec " + cote);
            }
            else if (cote <= 15.9 && cote >= 14)
            {
                Console.WriteLine("votre mention est C avec " + cote);
            }
            else if (cote <= 13.9 && cote >= 12)
            {
                Console.WriteLine("votre mention est D avec " + cote);
            }
            else if (cote <= 11.9 && cote >= 10)
            {
                Console.WriteLine("votre mention est E avec " + cote);
            }
            else if (cote <= 9.9 && cote >= 8)
            {
                Console.WriteLine("votre mention est F avec " + cote);
            }
            else 
            {
                Console.WriteLine("Desoler cette mention n'existe pas, tu as echouer");
            }
            Console.ReadKey();


        }
    }
}
