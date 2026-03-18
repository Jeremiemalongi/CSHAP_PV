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
    public partial class FrmProprietaire : UserControl
    {
        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-ID59J76\SQLEXPRESS;Initial Catalog=GestionVehiculeProprietaire;Integrated Security=True");

        void ChargerProprietaire()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Proprietaire", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dGVPro.DataSource = dt;
        }

        void AjouterProprietaire()
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO Proprietaire VALUES (@Id,@Nom,@Postnom,@Prenom,@Commune,@Quartier,@Avenue)", con);

            cmd.Parameters.AddWithValue("@Id", textNPro.Text);
            cmd.Parameters.AddWithValue("@Nom", textNom.Text);
            cmd.Parameters.AddWithValue("@Postnom", textPostnom.Text);
            cmd.Parameters.AddWithValue("@Prenom", textPrenom.Text);
            cmd.Parameters.AddWithValue("@Commune", cbmCommune.Text);
            cmd.Parameters.AddWithValue("@Quartier", cbmQuartier.Text);
            cmd.Parameters.AddWithValue("@Avenue", cbmAvenue.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Propriétaire enregistré");
            ChargerProprietaire();
        }

        void ModifierProprietaire()
        {
            SqlCommand cmd = new SqlCommand(
                "UPDATE Proprietaire SET Nom=@Nom,Postnom=@Postnom,Prenom=@Prenom,Commune=@Commune,Quartier=@Quartier,Avenue=@Avenue WHERE IdProprietaire=@Id", con);

            cmd.Parameters.AddWithValue("@Id", textNPro.Text);
            cmd.Parameters.AddWithValue("@Nom", textNom.Text);
            cmd.Parameters.AddWithValue("@Postnom", textPostnom.Text);
            cmd.Parameters.AddWithValue("@Prenom", textPrenom.Text);
            cmd.Parameters.AddWithValue("@Commune", cbmCommune.Text);
            cmd.Parameters.AddWithValue("@Quartier", cbmQuartier.Text);
            cmd.Parameters.AddWithValue("@Avenue", cbmAvenue.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Modification réussie");
            ChargerProprietaire();
        }

        void SupprimerProprietaire()
        {
            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Proprietaire WHERE IdProprietaire=@Id", con);
            cmd.Parameters.AddWithValue("@Id", textNPro.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Suppression réussie");
            ChargerProprietaire();
        }

        public FrmProprietaire()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FrmProprietaire_Load(object sender, EventArgs e)
        {
            ChargerProprietaire();
        }

        private void btnInsertPro_Click(object sender, EventArgs e)
        {
            AjouterProprietaire();
        }

        private void btnSupPro_Click(object sender, EventArgs e)
        {
            SupprimerProprietaire();
        }

        private void btnModPro_Click(object sender, EventArgs e)
        {
            ModifierProprietaire();
        }
    }
}
