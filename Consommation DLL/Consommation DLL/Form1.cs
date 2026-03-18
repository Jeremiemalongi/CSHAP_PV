using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SommeDeuxNombre;

namespace Consommation_DLL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            Class1 dll = new Class1();
            MessageBox.Show(dll.calculSomme(double.Parse(txtn1.Text),double.Parse(txtn1.Text)).ToString());
        }
    }
}
