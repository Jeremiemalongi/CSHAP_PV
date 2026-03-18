using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoucleDoWhile
{
    class Program
    {
        static void Main(string[] args)
        {
            int n = 1;
            do
            {
                Console.WriteLine(n + "Meilleur voeux cher Etudiant");
                n++;
            }
            while (n <= 49);
            Console.ReadKey(); 
        }
    }
}
