using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaisiAnneeDeNaissance
{
    class Program
    {
        static void Main(string[] args)
        {
            CalculeAge();
        }
        static void CalculeAge()
        {
            Console.WriteLine("Saisisez votre annee de naissance ");
            int ann = int.Parse(Console.ReadLine());
            int ag = DateTime.Now.Year - ann;
            Console.WriteLine("vous avez " + ag + "ans");
            Console.ReadLine();
            Console.ReadKey();
        }
    }
}
