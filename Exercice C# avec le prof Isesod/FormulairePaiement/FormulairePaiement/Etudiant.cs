using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormulairePaiement
{
    class Etudiant
    {
        private string numMat;

        public string NumMat
        {
            get { return numMat; }
            set { numMat = value; }
        }
        private string nom;

        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }
        private string postnom;

        public string Postnom
        {
            get { return postnom; }
            set { postnom = value; }
        }
        private string prenom;

        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }
        private string sexe;

        public string Sexe
        {
            get { return sexe; }
            set { sexe = value; }
        }
        public Etudiant()
        { 

        }
        public Etudiant( string num, string nm, string postnm, string prnm, string sex)
        {
            this.numMat = num;
            this.nom = nm;
            this.postnom = postnm;
            this.Prenom = prnm;
            this.sexe = sex;
        }
        public void enregistrer()
        {
            try
            {
                Connexion con = new Connexion();
                con.executerRqt("INSERT INTO Etudiant (numMat, nom, postnom, prenom, sexe) VALUES ('" + this.numMat + "','" + this.nom + "','" + this.postnom + "','" + this.prenom + "','" + this.sexe + "') ");
                MessageBox.Show("Enregistrement Reussi");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void modifier()
        {
            try
            {
                Connexion con = new Connexion();
                con.executerRqt("UPDATE Etudiant SET nom='" + this.nom + "',postnom='" + this.postnom + "',prenom='" + this.prenom + "',sexe='" + this.sexe + "'  WHERE numMat='"+ this.numMat + "' ") ;
                MessageBox.Show("La modification a Reussi");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void supprimer()
        {
            try
            {
                Connexion con = new Connexion();
                con.executerRqt("DELETE FROM Etudiant WHERE numMat='" + this.numMat + "' ");
                MessageBox.Show("La Suppresion a ete effetuer avec Succer");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


    }
}
