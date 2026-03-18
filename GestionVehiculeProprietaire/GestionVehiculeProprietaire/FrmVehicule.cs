using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace GestionVehiculeProprietaire
{
    public partial class FrmVehicule : UserControl
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-ID59J76\SQLEXPRESS;Initial Catalog=GestionVehiculeProprietaire;Integrated Security=True");

        void ChargerComboProprietaire()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT IdProprietaire, Nom + ' ' + Postnom + ' ' + Prenom AS NomComplet FROM Proprietaire", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cbProprietaire.DataSource = dt;
            cbProprietaire.DisplayMember = "NomComplet";
            cbProprietaire.ValueMember = "IdProprietaire";
        }

        void ChargerVehicule()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT V.IdVehicule, V.NumPlaque, V.Marque, V.TypeVehicule, V.AnnedeFab, V.DateMisCirc, " +
                "P.Nom + ' ' + P.Postnom + ' ' + P.Prenom AS Proprietaire " +
                "FROM Vehicule V INNER JOIN Proprietaire P ON V.IdProprietaire=P.IdProprietaire", con);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dGVVehicule.DataSource = dt;
        }

        void AjouterVehicule()
        {
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Vehicule VALUES (@Id,@Plaque,@Marque,@Type,@Annee,@Date,@IdProp)", con);

            cmd.Parameters.AddWithValue("@Id", txtNChassis.Text);
            cmd.Parameters.AddWithValue("@Plaque", txtNPlaque.Text);
            cmd.Parameters.AddWithValue("@Marque", cbmMarqueV.Text);
            cmd.Parameters.AddWithValue("@Type", cbmTypeV.Text);
            cmd.Parameters.AddWithValue("@Annee", txtAnnee.Text);
            cmd.Parameters.AddWithValue("@Date", dTPMiseC.Value);
            cmd.Parameters.AddWithValue("@IdProp", cbProprietaire.SelectedValue);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Véhicule enregistré");
            ChargerVehicule();
        }

        void ModifierVehicule()
        {
            SqlCommand cmd = new SqlCommand(
                "UPDATE Vehicule SET NumPlaque=@Plaque,Marque=@Marque,TypeVehicule=@Type," +
                "AnnedeFab=@Annee,DateMisCirc=@Date,IdProprietaire=@IdProp WHERE IdVehicule=@Id", con);

            cmd.Parameters.AddWithValue("@Id", txtNChassis.Text);
            cmd.Parameters.AddWithValue("@Plaque", txtNPlaque.Text);
            cmd.Parameters.AddWithValue("@Marque", cbmMarqueV.Text);
            cmd.Parameters.AddWithValue("@Type", cbmTypeV.Text);
            cmd.Parameters.AddWithValue("@Annee", txtAnnee.Text);
            cmd.Parameters.AddWithValue("@Date", dTPMiseC.Value);
            cmd.Parameters.AddWithValue("@IdProp", cbProprietaire.SelectedValue);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Modification réussie");
            ChargerVehicule();
        }

        void SupprimerVehicule()
        {
            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Vehicule WHERE IdVehicule=@Id", con);
            cmd.Parameters.AddWithValue("@Id", txtNChassis.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Suppression réussie");
            ChargerVehicule();
        }

        void AfficherRecu(int idVehicule)
        {
            SqlDataAdapter da = new SqlDataAdapter(
        "SELECT * FROM V_RecuVehicule WHERE IdVehicule = @Id", con);

            da.SelectCommand.Parameters.AddWithValue("@Id", idVehicule);

            DataTable dt = new DataTable();
            da.Fill(dt);

            crRecuVehicule rpt = new crRecuVehicule();
            rpt.Load(@"..\..\crRecuVehicule.rpt");
            rpt.SetDataSource(dt);

            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.Refresh();
        }


        public FrmVehicule()
        {
            InitializeComponent();
        }

        private void FrmVehicule_Load(object sender, EventArgs e)
        {
            ChargerComboProprietaire();
            ChargerVehicule();
        }

        private void btnINSERTVeh_Click(object sender, EventArgs e)
        {
            AjouterVehicule();
            int id = int.Parse(txtNChassis.Text);
            AfficherRecu(id);
        }

        private void btnMODVeh_Click(object sender, EventArgs e)
        {
            ModifierVehicule();
        }

        private void btnSUPVeh_Click(object sender, EventArgs e)
        {
            SupprimerVehicule();
        }
    }
}
