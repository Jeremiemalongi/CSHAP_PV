using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POOHeritage
{
    class Personne
    {
        private int idPers;

        protected int IdPers
        {
            get { return idPers; }
            set { idPers = value; }
        }
        private string nom;

        protected string Nom
        {
            get { return nom; }
            set { nom = value; }
        }
        private string prenom;

        protected string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }
        private string sexe;

        protected string Sexe
        {
            get { return sexe; }
            set { sexe = value; }
        }
        private string adress;

        protected string Adress
        {
            get { return adress; }
            set { adress = value; }
        }
        private string email;

        protected string Email
        {
            get { return email; }
            set { email = value; }
        }

     

        public void listePers()
        {
 
        }
    }
}
