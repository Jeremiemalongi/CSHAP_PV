using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgeCondition
{
    class Program
    {
        static void Main(string[] args)
        {
            int ag = 15;
            if (ag >= 18)
            {
                Console.WriteLine("Majeur");
            }
            else
            {
                Console.WriteLine("Mineur");
            }
            Console.ReadKey();
        }
    }
}
