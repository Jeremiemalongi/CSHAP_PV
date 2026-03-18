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
    public partial class frmSituation : UserControl
    {
        public frmSituation()
        {
            InitializeComponent();
        }

        private void frmSituation_Load(object sender, EventArgs e)
        {
            Connexion con = new Connexion();
            con.Connecter();
            con.cmd.Connection = con.cnx;
            con.cmd.CommandText = "select *FROM SituationGlobaal ";
            con.da.Fill(con.ds);
            SituationGlobale etat = new SituationGlobale();
            etat.SetDataSource(con.ds);
            crystalReportViewer1.ReportSource = etat;
            crystalReportViewer1.Refresh();
            con.deconnecter();

        }
    }
}
