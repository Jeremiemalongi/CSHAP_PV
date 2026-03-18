namespace GestionVehiculeProprietaire
{
    partial class FrmVehicule
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmVehicule));
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnSUPVeh = new System.Windows.Forms.Button();
            this.btnMODVeh = new System.Windows.Forms.Button();
            this.btnINSERTVeh = new System.Windows.Forms.Button();
            this.dGVVehicule = new System.Windows.Forms.DataGridView();
            this.cbmTypeV = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNChassis = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtNPlaque = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtAnnee = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.dTPMiseC = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.cbmMarqueV = new System.Windows.Forms.ComboBox();
            this.cbProprietaire = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGVVehicule)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(980, 266);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(48, 44);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 51;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(692, 266);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(48, 44);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 50;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(406, 266);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(48, 44);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 49;
            this.pictureBox1.TabStop = false;
            // 
            // btnSUPVeh
            // 
            this.btnSUPVeh.AutoSize = true;
            this.btnSUPVeh.BackColor = System.Drawing.Color.Teal;
            this.btnSUPVeh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSUPVeh.ForeColor = System.Drawing.Color.White;
            this.btnSUPVeh.Location = new System.Drawing.Point(1034, 266);
            this.btnSUPVeh.Name = "btnSUPVeh";
            this.btnSUPVeh.Size = new System.Drawing.Size(185, 44);
            this.btnSUPVeh.TabIndex = 48;
            this.btnSUPVeh.Text = "SUPPRIMER";
            this.btnSUPVeh.UseVisualStyleBackColor = false;
            this.btnSUPVeh.Click += new System.EventHandler(this.btnSUPVeh_Click);
            // 
            // btnMODVeh
            // 
            this.btnMODVeh.AutoSize = true;
            this.btnMODVeh.BackColor = System.Drawing.Color.Teal;
            this.btnMODVeh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMODVeh.ForeColor = System.Drawing.Color.White;
            this.btnMODVeh.Location = new System.Drawing.Point(746, 266);
            this.btnMODVeh.Name = "btnMODVeh";
            this.btnMODVeh.Size = new System.Drawing.Size(185, 44);
            this.btnMODVeh.TabIndex = 47;
            this.btnMODVeh.Text = "MODIFIER";
            this.btnMODVeh.UseVisualStyleBackColor = false;
            this.btnMODVeh.Click += new System.EventHandler(this.btnMODVeh_Click);
            // 
            // btnINSERTVeh
            // 
            this.btnINSERTVeh.AutoSize = true;
            this.btnINSERTVeh.BackColor = System.Drawing.Color.Teal;
            this.btnINSERTVeh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnINSERTVeh.ForeColor = System.Drawing.Color.White;
            this.btnINSERTVeh.Location = new System.Drawing.Point(460, 266);
            this.btnINSERTVeh.Name = "btnINSERTVeh";
            this.btnINSERTVeh.Size = new System.Drawing.Size(185, 44);
            this.btnINSERTVeh.TabIndex = 46;
            this.btnINSERTVeh.Text = "INSERT";
            this.btnINSERTVeh.UseVisualStyleBackColor = false;
            this.btnINSERTVeh.Click += new System.EventHandler(this.btnINSERTVeh_Click);
            // 
            // dGVVehicule
            // 
            this.dGVVehicule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVVehicule.Location = new System.Drawing.Point(398, 75);
            this.dGVVehicule.Name = "dGVVehicule";
            this.dGVVehicule.RowTemplate.Height = 28;
            this.dGVVehicule.Size = new System.Drawing.Size(855, 185);
            this.dGVVehicule.TabIndex = 45;
            // 
            // cbmTypeV
            // 
            this.cbmTypeV.FormattingEnabled = true;
            this.cbmTypeV.Items.AddRange(new object[] {
            "Classe C",
            "Classe E",
            "Classe S",
            " G-Class",
            " GLC",
            "Sprinter",
            "Série 3",
            "Série 5",
            " X3",
            " X5",
            " X6",
            "Corolla",
            "Camry",
            " Land Cruiser",
            " Prado",
            "Urus",
            "Aventador",
            "Huracán",
            "488",
            " Roma",
            " Portofino"});
            this.cbmTypeV.Location = new System.Drawing.Point(183, 165);
            this.cbmTypeV.Name = "cbmTypeV";
            this.cbmTypeV.Size = new System.Drawing.Size(207, 28);
            this.cbmTypeV.TabIndex = 38;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(454, 16);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(398, 32);
            this.label1.TabIndex = 32;
            this.label1.Text = "LA GESTION DE VEHICULE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(21, 64);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(154, 29);
            this.label2.TabIndex = 31;
            this.label2.Text = "N° Chassis :";
            // 
            // txtNChassis
            // 
            this.txtNChassis.Location = new System.Drawing.Point(183, 67);
            this.txtNChassis.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtNChassis.Name = "txtNChassis";
            this.txtNChassis.Size = new System.Drawing.Size(207, 26);
            this.txtNChassis.TabIndex = 30;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Teal;
            this.label9.Location = new System.Drawing.Point(21, 98);
            this.label9.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(144, 29);
            this.label9.TabIndex = 53;
            this.label9.Text = "N° Plaque :";
            // 
            // txtNPlaque
            // 
            this.txtNPlaque.Location = new System.Drawing.Point(183, 101);
            this.txtNPlaque.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtNPlaque.Name = "txtNPlaque";
            this.txtNPlaque.Size = new System.Drawing.Size(207, 26);
            this.txtNPlaque.TabIndex = 52;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Teal;
            this.label10.Location = new System.Drawing.Point(21, 132);
            this.label10.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(152, 29);
            this.label10.TabIndex = 55;
            this.label10.Text = "Marque  V  :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Teal;
            this.label11.Location = new System.Drawing.Point(21, 165);
            this.label11.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(109, 29);
            this.label11.TabIndex = 57;
            this.label11.Text = "Type V :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Teal;
            this.label12.Location = new System.Drawing.Point(0, 200);
            this.label12.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(175, 29);
            this.label12.TabIndex = 59;
            this.label12.Text = "Anne de Fab :";
            // 
            // txtAnnee
            // 
            this.txtAnnee.Location = new System.Drawing.Point(183, 200);
            this.txtAnnee.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtAnnee.Name = "txtAnnee";
            this.txtAnnee.Size = new System.Drawing.Size(207, 26);
            this.txtAnnee.TabIndex = 58;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Teal;
            this.label13.Location = new System.Drawing.Point(5, 231);
            this.label13.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(162, 29);
            this.label13.TabIndex = 61;
            this.label13.Text = "Date Mise C:";
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Location = new System.Drawing.Point(17, 316);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.Size = new System.Drawing.Size(1236, 332);
            this.crystalReportViewer1.TabIndex = 62;
            // 
            // dTPMiseC
            // 
            this.dTPMiseC.Location = new System.Drawing.Point(183, 233);
            this.dTPMiseC.Name = "dTPMiseC";
            this.dTPMiseC.Size = new System.Drawing.Size(207, 26);
            this.dTPMiseC.TabIndex = 63;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(21, 272);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 29);
            this.label3.TabIndex = 65;
            this.label3.Text = "N° Pro :";
            // 
            // cbmMarqueV
            // 
            this.cbmMarqueV.FormattingEnabled = true;
            this.cbmMarqueV.Items.AddRange(new object[] {
            "Mercedes-Benz",
            "BMW",
            "Toyota",
            "Lamborghini",
            "Ferrari"});
            this.cbmMarqueV.Location = new System.Drawing.Point(185, 131);
            this.cbmMarqueV.Name = "cbmMarqueV";
            this.cbmMarqueV.Size = new System.Drawing.Size(207, 28);
            this.cbmMarqueV.TabIndex = 66;
            // 
            // cbProprietaire
            // 
            this.cbProprietaire.FormattingEnabled = true;
            this.cbProprietaire.Location = new System.Drawing.Point(183, 273);
            this.cbProprietaire.Name = "cbProprietaire";
            this.cbProprietaire.Size = new System.Drawing.Size(207, 28);
            this.cbProprietaire.TabIndex = 67;
            // 
            // FrmVehicule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.cbProprietaire);
            this.Controls.Add(this.cbmMarqueV);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dTPMiseC);
            this.Controls.Add(this.crystalReportViewer1);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtAnnee);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtNPlaque);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnSUPVeh);
            this.Controls.Add(this.btnMODVeh);
            this.Controls.Add(this.btnINSERTVeh);
            this.Controls.Add(this.dGVVehicule);
            this.Controls.Add(this.cbmTypeV);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNChassis);
            this.Name = "FrmVehicule";
            this.Size = new System.Drawing.Size(1279, 651);
            this.Load += new System.EventHandler(this.FrmVehicule_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGVVehicule)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnSUPVeh;
        private System.Windows.Forms.Button btnMODVeh;
        private System.Windows.Forms.Button btnINSERTVeh;
        private System.Windows.Forms.DataGridView dGVVehicule;
        private System.Windows.Forms.ComboBox cbmTypeV;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNChassis;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtNPlaque;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtAnnee;
        private System.Windows.Forms.Label label13;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private System.Windows.Forms.DateTimePicker dTPMiseC;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbmMarqueV;
        private System.Windows.Forms.ComboBox cbProprietaire;
    }
}
