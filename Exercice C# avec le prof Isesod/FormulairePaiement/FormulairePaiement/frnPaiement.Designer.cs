namespace FormulairePaiement
{
    partial class frnPaiement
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
            this.dGVPaie = new System.Windows.Forms.DataGridView();
            this.btnSupPaie = new System.Windows.Forms.Button();
            this.btnModPaie = new System.Windows.Forms.Button();
            this.btnEnrePaie = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMP = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbNP = new System.Windows.Forms.ComboBox();
            this.dTP1 = new System.Windows.Forms.DateTimePicker();
            this.cmbNET = new System.Windows.Forms.ComboBox();
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.dGVPaie)).BeginInit();
            this.SuspendLayout();
            // 
            // dGVPaie
            // 
            this.dGVPaie.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVPaie.Location = new System.Drawing.Point(623, 72);
            this.dGVPaie.Name = "dGVPaie";
            this.dGVPaie.RowTemplate.Height = 28;
            this.dGVPaie.Size = new System.Drawing.Size(475, 181);
            this.dGVPaie.TabIndex = 29;
            this.dGVPaie.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVPaie_CellClick);
            // 
            // btnSupPaie
            // 
            this.btnSupPaie.Location = new System.Drawing.Point(952, 264);
            this.btnSupPaie.Name = "btnSupPaie";
            this.btnSupPaie.Size = new System.Drawing.Size(149, 56);
            this.btnSupPaie.TabIndex = 28;
            this.btnSupPaie.Text = "SUPPRIMER";
            this.btnSupPaie.UseVisualStyleBackColor = true;
            this.btnSupPaie.Click += new System.EventHandler(this.btnSupPaie_Click);
            // 
            // btnModPaie
            // 
            this.btnModPaie.Location = new System.Drawing.Point(430, 264);
            this.btnModPaie.Name = "btnModPaie";
            this.btnModPaie.Size = new System.Drawing.Size(191, 56);
            this.btnModPaie.TabIndex = 27;
            this.btnModPaie.Text = "MODIFIER";
            this.btnModPaie.UseVisualStyleBackColor = true;
            this.btnModPaie.Click += new System.EventHandler(this.btnModPaie_Click);
            // 
            // btnEnrePaie
            // 
            this.btnEnrePaie.Location = new System.Drawing.Point(17, 264);
            this.btnEnrePaie.Name = "btnEnrePaie";
            this.btnEnrePaie.Size = new System.Drawing.Size(150, 56);
            this.btnEnrePaie.TabIndex = 26;
            this.btnEnrePaie.Text = "ENREGISTRER";
            this.btnEnrePaie.UseVisualStyleBackColor = true;
            this.btnEnrePaie.Click += new System.EventHandler(this.btnEnrePaie_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(92, 215);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(106, 20);
            this.label6.TabIndex = 24;
            this.label6.Text = "Nom Etudiant";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // txtMP
            // 
            this.txtMP.Location = new System.Drawing.Point(304, 98);
            this.txtMP.Name = "txtMP";
            this.txtMP.Size = new System.Drawing.Size(249, 26);
            this.txtMP.TabIndex = 23;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(92, 173);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 20);
            this.label5.TabIndex = 19;
            this.label5.Text = "Date de Paiement";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(92, 104);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 20);
            this.label4.TabIndex = 18;
            this.label4.Text = "Montant Payer";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(92, 136);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(135, 20);
            this.label3.TabIndex = 17;
            this.label3.Text = "Notif de Paiement";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(92, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 20);
            this.label2.TabIndex = 16;
            this.label2.Text = "N° Paiement";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(298, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(367, 32);
            this.label1.TabIndex = 15;
            this.label1.Text = "FORMULAIRE PAIEMENT";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // cmbNP
            // 
            this.cmbNP.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
            this.cmbNP.FormattingEnabled = true;
            this.cmbNP.Location = new System.Drawing.Point(304, 136);
            this.cmbNP.Name = "cmbNP";
            this.cmbNP.Size = new System.Drawing.Size(249, 28);
            this.cmbNP.TabIndex = 30;
            this.cmbNP.SelectedIndexChanged += new System.EventHandler(this.cmbNP_SelectedIndexChanged);
            // 
            // dTP1
            // 
            this.dTP1.Location = new System.Drawing.Point(304, 173);
            this.dTP1.Name = "dTP1";
            this.dTP1.Size = new System.Drawing.Size(249, 26);
            this.dTP1.TabIndex = 32;
            // 
            // cmbNET
            // 
            this.cmbNET.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.RecentlyUsedList;
            this.cmbNET.FormattingEnabled = true;
            this.cmbNET.Location = new System.Drawing.Point(304, 215);
            this.cmbNET.Name = "cmbNET";
            this.cmbNET.Size = new System.Drawing.Size(249, 28);
            this.cmbNET.TabIndex = 33;
            this.cmbNET.SelectedIndexChanged += new System.EventHandler(this.cmbNET_SelectedIndexChanged);
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Location = new System.Drawing.Point(17, 335);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.Size = new System.Drawing.Size(1084, 296);
            this.crystalReportViewer1.TabIndex = 34;
            // 
            // frnPaiement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.crystalReportViewer1);
            this.Controls.Add(this.cmbNET);
            this.Controls.Add(this.dTP1);
            this.Controls.Add(this.cmbNP);
            this.Controls.Add(this.dGVPaie);
            this.Controls.Add(this.btnSupPaie);
            this.Controls.Add(this.btnModPaie);
            this.Controls.Add(this.btnEnrePaie);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtMP);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frnPaiement";
            this.Size = new System.Drawing.Size(1473, 691);
            this.Load += new System.EventHandler(this.frnPaiement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVPaie)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dGVPaie;
        private System.Windows.Forms.Button btnSupPaie;
        private System.Windows.Forms.Button btnModPaie;
        private System.Windows.Forms.Button btnEnrePaie;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMP;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbNP;
        private System.Windows.Forms.DateTimePicker dTP1;
        private System.Windows.Forms.ComboBox cmbNET;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
    }
}
