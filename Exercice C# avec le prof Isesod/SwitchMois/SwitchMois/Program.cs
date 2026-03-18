using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SwitchMois
{
    class Program
    {
        static void Main(string[] args)
        {
            int mois;
            Console.Write("Bonjour monsieur MALONGI LISUMBU JEREMIE, Entrez le numéro du mois (1 à 12) : ");
            string saisie = Console.ReadLine();
            

            if (int.TryParse(saisie, out mois))
            {
                switch (mois)
                {
                    case 1:
                        Console.WriteLine("On est en Janvier");
                        break;
                    case 2:
                        Console.WriteLine("On est en Février");
                        break;
                    case 3:
                        Console.WriteLine("On est en Mars");
                        break;
                    case 4:
                        Console.WriteLine("On est en Avril");
                        break;
                    case 5:
                        Console.WriteLine("On est en Mai");
                        break;
                    case 6:
                        Console.WriteLine("On est en Juin");
                        break;
                    case 7:
                        Console.WriteLine("On est en Juillet");
                        break;
                    case 8:
                        Console.WriteLine("On est en Août");
                        break;
                    case 9:
                        Console.WriteLine("On est en Septembre");
                        break;
                    case 10:
                        Console.WriteLine("On est en Octobre");
                        break;
                    case 11:
                        Console.WriteLine("On est en Novembre");
                        break;
                    case 12:
                        Console.WriteLine("On est en Décembre");
                        break;
                    default:
                        Console.WriteLine("Numéro invalide. Veuillez entrer un nombre entre 1 et 12.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Entrée invalide. Veuillez entrer un nombre.");
            }

            Console.WriteLine("Appuyez sur une touche pour quitter...");
            Console.ReadKey();
        }
    }
}