using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormulairePaiement
{
    class Paiement
    {
        private int numPaie;

        public int NumPaie
        {
            get { return numPaie; }
            set { numPaie = value; }
        }
        private string montant;

        public string Montant
        {
            get { return montant; }
            set { montant = value; }
        }
        private string motif;

        public string Motif
        {
            get { return motif; }
            set { motif = value; }
        }
        private DateTime datePaie;

        public DateTime DatePaie
        {
            get { return datePaie; }
            set { datePaie = value; }
        }
        private string numMat;

        public string NumMat
        {
            get { return numMat; }
            set { numMat = value; }
        }
        public Paiement()
        {
 
        }
        public Paiement(int nmPai, string mntPaie, string mtfPaie, DateTime dtPaie, string nummat)
        {
            this.numPaie = nmPai;
            this.montant = mntPaie;
            this.motif = mtfPaie;
            this.datePaie = dtPaie;
            this.numMat = nummat;
          
        }
        public void enregistrer()
        {
            try
            {
                Connexion con = new Connexion();
                con.executerRqt("INSERT INTO Paiement (montant, motif, datePaie) VALUES ('" + this.montant + "','" + this.motif + "','" + this.datePaie + "', (SELECT numMat FROM Etudiant WHERE CONCAT(nom, ' ',postnom,' ',prenom)='"+ this.numMat +"')) ");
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
                con.executerRqt("UPDATE Paiement SET montant='" + this.montant + "',motif='" + this.motif + "',datePaie='" + this.datePaie + "' WHERE numPaie='" + this.numPaie + "' ");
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
                con.executerRqt("DELETE FROM Paiement WHERE numPaie='" + this.numPaie + "' ");
                MessageBox.Show("La Suppresion a ete effetuer avec Succer");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
