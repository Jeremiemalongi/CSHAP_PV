using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ModuloDeuxNombre;

namespace ConsommationModulo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btncalModulo_Click(object sender, EventArgs e)
        {

            try
            {
                int a = int.Parse(txtn1.Text);
                int b = int.Parse(txtn2.Text);

                Class1 calMod = new Class1();

                int resultat = calMod.modulo(a, b);

                lblResultat.Text = "Résultat : " + resultat;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

          
        }
    }
}
