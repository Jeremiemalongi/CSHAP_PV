namespace FormulairePaiement
{
    partial class FrnEtudiant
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textnum = new System.Windows.Forms.TextBox();
            this.textprenm = new System.Windows.Forms.TextBox();
            this.textpostnm = new System.Windows.Forms.TextBox();
            this.textNom = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.comboSex = new System.Windows.Forms.ComboBox();
            this.btnEnre = new System.Windows.Forms.Button();
            this.btnModi = new System.Windows.Forms.Button();
            this.btnSup = new System.Windows.Forms.Button();
            this.dGVEt = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dGVEt)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(330, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(363, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "FORMULAIRE ETUDIANT";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(124, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "N° Matricule";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(124, 229);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Postnom";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(124, 176);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Nom";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(124, 284);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Prenom";
            // 
            // textnum
            // 
            this.textnum.Location = new System.Drawing.Point(336, 115);
            this.textnum.Name = "textnum";
            this.textnum.Size = new System.Drawing.Size(249, 26);
            this.textnum.TabIndex = 5;
            this.textnum.TextChanged += new System.EventHandler(this.textnum_TextChanged);
            // 
            // textprenm
            // 
            this.textprenm.Location = new System.Drawing.Point(336, 284);
            this.textprenm.Name = "textprenm";
            this.textprenm.Size = new System.Drawing.Size(249, 26);
            this.textprenm.TabIndex = 6;
            // 
            // textpostnm
            // 
            this.textpostnm.Location = new System.Drawing.Point(336, 229);
            this.textpostnm.Name = "textpostnm";
            this.textpostnm.Size = new System.Drawing.Size(249, 26);
            this.textpostnm.TabIndex = 7;
            this.textpostnm.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // textNom
            // 
            this.textNom.Location = new System.Drawing.Point(336, 173);
            this.textNom.Name = "textNom";
            this.textNom.Size = new System.Drawing.Size(249, 26);
            this.textNom.TabIndex = 8;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(124, 342);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 20);
            this.label6.TabIndex = 9;
            this.label6.Text = "Sexe";
            // 
            // comboSex
            // 
            this.comboSex.FormattingEnabled = true;
            this.comboSex.Location = new System.Drawing.Point(336, 339);
            this.comboSex.Name = "comboSex";
            this.comboSex.Size = new System.Drawing.Size(249, 28);
            this.comboSex.TabIndex = 10;
            this.comboSex.SelectedIndexChanged += new System.EventHandler(this.comboSex_SelectedIndexChanged);
            // 
            // btnEnre
            // 
            this.btnEnre.Location = new System.Drawing.Point(46, 405);
            this.btnEnre.Name = "btnEnre";
            this.btnEnre.Size = new System.Drawing.Size(150, 56);
            this.btnEnre.TabIndex = 11;
            this.btnEnre.Text = "ENREGISTRER";
            this.btnEnre.UseVisualStyleBackColor = true;
            this.btnEnre.Click += new System.EventHandler(this.btnEnre_Click);
            // 
            // btnModi
            // 
            this.btnModi.Location = new System.Drawing.Point(481, 405);
            this.btnModi.Name = "btnModi";
            this.btnModi.Size = new System.Drawing.Size(191, 56);
            this.btnModi.TabIndex = 12;
            this.btnModi.Text = "MODIFIER";
            this.btnModi.UseVisualStyleBackColor = true;
            this.btnModi.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnSup
            // 
            this.btnSup.Location = new System.Drawing.Point(953, 414);
            this.btnSup.Name = "btnSup";
            this.btnSup.Size = new System.Drawing.Size(149, 56);
            this.btnSup.TabIndex = 13;
            this.btnSup.Text = "SUPPRIMER";
            this.btnSup.UseVisualStyleBackColor = true;
            this.btnSup.Click += new System.EventHandler(this.btnSup_Click);
            // 
            // dGVEt
            // 
            this.dGVEt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVEt.Location = new System.Drawing.Point(622, 110);
            this.dGVEt.Name = "dGVEt";
            this.dGVEt.RowTemplate.Height = 28;
            this.dGVEt.Size = new System.Drawing.Size(549, 252);
            this.dGVEt.TabIndex = 14;
            this.dGVEt.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVEt_CellClick);
            this.dGVEt.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVEt_CellContentClick);
            // 
            // FrnEtudiant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dGVEt);
            this.Controls.Add(this.btnSup);
            this.Controls.Add(this.btnModi);
            this.Controls.Add(this.btnEnre);
            this.Controls.Add(this.comboSex);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textNom);
            this.Controls.Add(this.textpostnm);
            this.Controls.Add(this.textprenm);
            this.Controls.Add(this.textnum);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FrnEtudiant";
            this.Size = new System.Drawing.Size(1416, 601);
            this.Load += new System.EventHandler(this.FrnEtudiant_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVEt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textnum;
        private System.Windows.Forms.TextBox textprenm;
        private System.Windows.Forms.TextBox textpostnm;
        private System.Windows.Forms.TextBox textNom;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboSex;
        private System.Windows.Forms.Button btnEnre;
        private System.Windows.Forms.Button btnModi;
        private System.Windows.Forms.Button btnSup;
        private System.Windows.Forms.DataGridView dGVEt;
    }
}
