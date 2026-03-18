using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POOHeritage
{
    class Etudiant:Personne
    {
        private string InstProvenc;

        public string InstProvenc1
        {
            get { return InstProvenc; }
            set { InstProvenc = value; }
        }
        private string nEtude;

        public string NEtude
        {
            get { return nEtude; }
            set { nEtude = value; }
        }
        public void listeEtud()
        {
            Etudiant etud1 = new Etudiant(1, " MALONGI ", "JEREMIE", "      M  ", " Goma ", "jeremiemalongi@gmail.com", "   ISIG-GOMA   ", "     L3 RIT");
            Console.WriteLine(etud1.IdPers + " " + etud1.Nom + " " + etud1.Prenom + " " + etud1.Sexe + " " + etud1.Adress + " " + etud1.Email + " " + etud1.InstProvenc + " " + etud1.NEtude);
            Console.ReadKey();

        }
        public Etudiant()
        {
 
        }
        public Etudiant(int id, string nm, string prenm,string sex, string adrss, string eml, string instP, string niv)
        {
            this.IdPers = id;
            this.Nom = nm;
            this.Prenom = prenm;
            this.Sexe = sex;
            this.Adress = adrss;
            this.Email = eml;
            this.InstProvenc = instP;
            this.NEtude = niv;


        }
    }
}
