namespace ConsommationModulo
{
    partial class Form1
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

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btncalModulo = new System.Windows.Forms.Button();
            this.txtn1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtn2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblResultat = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Goldenrod;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(49, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "PREMIER NOMBRE  :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // btncalModulo
            // 
            this.btncalModulo.BackColor = System.Drawing.Color.Crimson;
            this.btncalModulo.Location = new System.Drawing.Point(137, 236);
            this.btncalModulo.Name = "btncalModulo";
            this.btncalModulo.Size = new System.Drawing.Size(174, 52);
            this.btncalModulo.TabIndex = 1;
            this.btncalModulo.Text = "CALCULE MODULO";
            this.btncalModulo.UseVisualStyleBackColor = false;
            this.btncalModulo.Click += new System.EventHandler(this.btncalModulo_Click);
            // 
            // txtn1
            // 
            this.txtn1.Location = new System.Drawing.Point(298, 113);
            this.txtn1.Name = "txtn1";
            this.txtn1.Size = new System.Drawing.Size(100, 26);
            this.txtn1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Goldenrod;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(49, 175);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(218, 22);
            this.label2.TabIndex = 3;
            this.label2.Text = "DEUXIEME NOMBRE  :";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtn2
            // 
            this.txtn2.Location = new System.Drawing.Point(298, 175);
            this.txtn2.Name = "txtn2";
            this.txtn2.Size = new System.Drawing.Size(100, 26);
            this.txtn2.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.label3.Font = new System.Drawing.Font("Californian FB", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(33, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(401, 23);
            this.label3.TabIndex = 5;
            this.label3.Text = "GROUPE 4 MODULO DE DEUX NOMBRE";
            // 
            // lblResultat
            // 
            this.lblResultat.Location = new System.Drawing.Point(186, 315);
            this.lblResultat.Name = "lblResultat";
            this.lblResultat.Size = new System.Drawing.Size(100, 26);
            this.lblResultat.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.ClientSize = new System.Drawing.Size(483, 392);
            this.Controls.Add(this.lblResultat);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtn2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtn1);
            this.Controls.Add(this.btncalModulo);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btncalModulo;
        private System.Windows.Forms.TextBox txtn1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtn2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox lblResultat;
    }
}

