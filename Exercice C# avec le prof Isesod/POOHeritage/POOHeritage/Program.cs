using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POOHeritage
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bienvenue voici le Nombre des Agents : ");
            Console.WriteLine("N°"+" NOM "+ "   PRENOM "+ "    SEXE "+"ADRESSE"+"          EMAIL     "+ "        FONCTION"+"     ETAT_CIVILE");
            Console.ReadKey();
            // Appelation de liste des Agents
            Agent ag = new Agent();
            ag.listeAg();
            // Appelation de liste des Etudiants
            Console.WriteLine("Voici le Nombre des Etudiants : ");
            Console.WriteLine("N°"+ "    NOM "+ "    PRENOM "+ "   SEXE "+ "ADRESSE"+ "         EMAIL     "+ "    INSTITUT_PROVENANCE"+ "    NIVEAU_ETUDE");
            Console.ReadKey();
            Etudiant etd = new Etudiant();
            etd.listeEtud();
        }
    }
}
