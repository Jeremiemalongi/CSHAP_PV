using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormulairePaiement
{
    public partial class frnPaiement : UserControl
    {
        public frnPaiement()
        {
            InitializeComponent();
        }

        private void btnEnrePaie_Click(object sender, EventArgs e)
        {
            //Paiement paie = new Paiement(0,txtMP.Text, cmbNP.Text, dTP1.Value);
            //paie.enregistrer();
            //initialiser();
            //chargementDGV();
            chargerRecu();

        }
        private void chargerRecu()
        {
            Connexion con = new Connexion();
            con.Connecter();
            con.cmd.Connection = con.cnx;
            con.cmd.CommandText = "select *FROM Recu order by numPaie desc ";
            con.da.Fill(con.dt);
            recu etat = new recu();
            etat.SetDataSource(con.dt);
            crystalReportViewer1.ReportSource = etat;
            crystalReportViewer1.Refresh();
            con.deconnecter();
        }
        private void notifP()
        {
            cmbNP.Items.Add("Frais Academique");
            cmbNP.Items.Add("Frais Inscription");
            cmbNP.Items.Add("Frais de Construction");
            cmbNP.Items.Add("Frais de Rapport de Stage");
            
        }

        private void frnPaiement_Load(object sender, EventArgs e)
        {
            notifP();
            initialiser();
            chargementDGV();
            Connexion con = new Connexion();
            con.ChargeCombo("Select CONCAT(nom,' ', postnom, ' ', prenom) as Et From Etudiant", cmbNET,"Et", "Et");
            
        }

        private void dGVPaie_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMP.Text = dGVPaie.CurrentRow.Cells[1].Value.ToString();
            cmbNP.Text = dGVPaie.CurrentRow.Cells[2].Value.ToString();
            dTP1.Value = Convert.ToDateTime(dGVPaie.CurrentRow.Cells[3].Value);
        }
        private void initialiser()
        {
            txtMP.Clear();
            cmbNP.Text = "";
            dTP1.Value = DateTime.Now;
            txtMP.Focus();
        }
        private void chargementDGV()
        {
            Connexion con = new Connexion();
            con.chargerDGV("SELECT *FROM Paiement", dGVPaie);

        }

        private void btnModPaie_Click(object sender, EventArgs e)
        {
            //Paiement paie = new Paiement(0, txtMP.Text, cmbNP.Text, dTP1.Value);
            //paie.modifier();
            //chargementDGV();
            //initialiser();
           
            
        }

        private void btnSupPaie_Click(object sender, EventArgs e)
        {
            //Paiement paie = new Paiement(0, txtMP.Text, cmbNP.Text, dTP1.Value);
            //paie.supprimer();
            //chargementDGV();
            //initialiser();
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void cmbNP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbNET_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
