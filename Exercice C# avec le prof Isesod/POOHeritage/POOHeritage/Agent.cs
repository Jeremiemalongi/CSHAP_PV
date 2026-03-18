using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POOHeritage
{
    class Agent:Personne
    {
        private string fonct;

        public string Fonct
        {
            get { return fonct; }
            set { fonct = value; }
        }
        private string etCiv;

        public string EtCiv
        {
            get { return etCiv; }
            set { etCiv = value; }
        }

        public void listeAg()
        {
            Agent ag1 = new Agent (1, "MALONGI","JEREMIE","     M","  Goma","   jeremiemalongi@gmail.com", "      DG  ", "   Celibataire");
            Console.WriteLine(ag1.IdPers + " " + ag1.Nom + " " + ag1.Prenom + " " + ag1.Sexe + " " + ag1.Adress + " " + ag1.Email + " " + ag1.Fonct + " " + ag1.EtCiv);
            Console.ReadKey();

        }
        public Agent( )
        {
 
        }
        public Agent(int id, string nm, string prenm,string sex, string adrss, string eml, string fonc, string etcv)
        {
            this.IdPers = id;
            this.Nom = nm;
            this.Prenom = prenm;
            this.Sexe = sex;
            this.Adress = adrss;
            this.Email = eml;
            this.Fonct = fonc;
            this.EtCiv = etcv;


        }
    }
}
