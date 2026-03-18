using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormulairePaiement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void etudiantToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrnEtudiant frm = new FrnEtudiant();
            panel1.Controls.Clear();
            panel1.Controls.Add(frm);

        }

        private void paiementToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frnPaiement frmp = new frnPaiement();
            panel1.Controls.Clear();
            panel1.Controls.Add(frmp);
        }

        private void situationGlobalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSituation frm = new frmSituation();
            panel1.Controls.Clear();
            panel1.Controls.Add(frm);

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void saisiToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
