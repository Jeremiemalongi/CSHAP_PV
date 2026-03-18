using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POOCours
{
    class Cours
    {
        private string codeCours;

        public string CodeCours
        {
            get { return codeCours; }
            set { codeCours = value; }
        }
        private string designCours;

        public string DesignCours
        {
            get { return designCours; }
            set { designCours = value; }
        }
        private int nbreCred;

        public int NbreCred
        {
            get { return nbreCred; }
            set { nbreCred = value; }
        }

        public void listeCours()
        {
            Cours cour1 = new Cours("001", "Genie Logiciel", 1);
            Cours cour2 = new Cours("002", "Base de Donnee", 2);
            Console.WriteLine(cour1.codeCours + " " + cour1.designCours + " " + cour1.nbreCred);
            Console.WriteLine(cour2.codeCours + " " + cour2.designCours + " " + cour2.nbreCred);
            Console.ReadKey();
        }
        // Constructeur par defaut
        public Cours()
        {
 
        }
        // Constructeur parametrer
        public Cours(string cod, string desi, int nbre)
        {
            this.codeCours = cod;
            this.designCours = desi;
            this.nbreCred = nbre;

        }
    }
}
