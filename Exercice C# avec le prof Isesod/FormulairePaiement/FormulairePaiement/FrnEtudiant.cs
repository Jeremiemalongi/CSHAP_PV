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
    public partial class FrnEtudiant : UserControl
    {
        public FrnEtudiant()
        {
            InitializeComponent();
        }



        private void btnEnre_Click(object sender, EventArgs e)
        {
            Etudiant et = new Etudiant(textnum.Text,textNom.Text,textpostnm.Text,textprenm.Text,comboSex.Text);
            et.enregistrer();
            initialiser();
            chargementDGV();

        }
        private void chargementDGV()
        {
            Connexion con = new Connexion();
            con.chargerDGV("SELECT *FROM Etudiant", dGVEt);

        }
        private void label1_Click(object sender, EventArgs e)
        {
        }        

        private void label2_Click(object sender, EventArgs e)
        {
        }
        private void textnum_TextChanged(object sender, EventArgs e)
        {
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Etudiant et = new Etudiant(textnum.Text, textNom.Text, textpostnm.Text, textprenm.Text, comboSex.Text);
            et.modifier();
            initialiser();
            chargementDGV();
        }

        private void comboSex_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FrnEtudiant_Load(object sender, EventArgs e)
        {
            chargementDGV();
            sexe();
        }
        private void initialiser()
        {
            textnum.Clear();
            textNom.Text = "";
            textpostnm.Text = "";
            textprenm.Text = "";
            comboSex.Text = "";
            textnum.Focus();
        }

        private void dGVEt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dGVEt_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textnum.Text = dGVEt.CurrentRow.Cells[0].Value.ToString();
            textNom.Text = dGVEt.CurrentRow.Cells[1].Value.ToString();
            textpostnm.Text = dGVEt.CurrentRow.Cells[2].Value.ToString();
            textprenm.Text = dGVEt.CurrentRow.Cells[3].Value.ToString();
            comboSex.Text = dGVEt.CurrentRow.Cells[4].Value.ToString();
        }

        private void btnSup_Click(object sender, EventArgs e)
        {
            Etudiant et = new Etudiant(textnum.Text, textNom.Text, textpostnm.Text, textprenm.Text, comboSex.Text);
            et.supprimer();
            initialiser();
            chargementDGV();
        }
        private void sexe()
        {
            comboSex.Items.Add("MASCULIN");
            comboSex.Items.Add("FEMININ");
        }
    }
}
