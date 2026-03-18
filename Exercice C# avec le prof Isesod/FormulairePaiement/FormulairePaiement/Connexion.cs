using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace FormulairePaiement
{
    class Connexion
    {
        public SqlConnection cnx = new SqlConnection();
        public SqlCommand cmd = new SqlCommand();
        public SqlDataAdapter da;
        public DataSet ds;
        public DataTable dt;

        public Connexion()
        {
            da = new SqlDataAdapter(cmd);
            ds = new DataSet();
            dt = new DataTable();
        }

        public void Connecter()
        {
            if (cnx.State == ConnectionState.Closed)
            {
                cnx.ConnectionString = @"Data Source=DESKTOP-ID59J76\SQLEXPRESS;Initial Catalog=BD_L3_RIT_2026;Integrated Security=True";
                cnx.Open();
            }
        }
        public void deconnecter()
        {

            if (cnx.State == ConnectionState.Open)
            {
                cnx.Close();
            }
        }
        public void executerRqt(string rqt)
        {
            Connecter();
            cmd.Connection = cnx;
            cmd.CommandText = rqt;
            cmd.ExecuteNonQuery();
            deconnecter();
        }
        public void chargerDGV(string rqt, DataGridView dgv)
        {
            Connecter();
            cmd.Connection = cnx;
            cmd.CommandText = rqt;
            da.SelectCommand = cmd;
            da.Fill(ds);
            dgv.DataSource = ds.Tables[0];
            deconnecter();


        }
        public void ChargeCombo(string rqt, ComboBox CmbNET, string valeur, string champ)
        { 
            Connecter(); // Quverture de la connexion
            cmd.Connection = cnx;// On relie l'objet connectenà l'objet, command
            cmd. CommandText = rqt;
            da. SelectCommand = cmd;
            da. Fill (ds);
            CmbNET.ValueMember = valeur;//On ajoute les valeurs
            CmbNET.DisplayMember = champ;// On specifie le nom de la colonne
            CmbNET. DataSource = ds.Tables[0];// chargement de donnee dans un seul champ
            deconnecter();
        }
        
      
    }
}
