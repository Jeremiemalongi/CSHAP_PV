using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FonctionSomme
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Saisisez le premier nombre :");
            double nbre1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Saisisez le deuxieme nombre :");
            double nbre2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Votre somme est de :" + somme(nbre1, nbre2));
            Console.ReadKey();
        }
        static double somme( double n1, double n2)
        {
            double som = n1 + n2;
            return som;
        }
    }
}
