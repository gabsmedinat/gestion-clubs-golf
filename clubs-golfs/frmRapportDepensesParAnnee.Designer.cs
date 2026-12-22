namespace clubs_golfs
{
    partial class frmRapportDepensesParAnnee
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRapportDepensesParAnnee));
            this.btnFermer = new System.Windows.Forms.Button();
            this.grpTotaux = new System.Windows.Forms.GroupBox();
            this.lblMoyenneDepenses = new System.Windows.Forms.Label();
            this.lblNombreDepenses = new System.Windows.Forms.Label();
            this.lblMontantTotal = new System.Windows.Forms.Label();
            this.dgDepensesParAnnee = new System.Windows.Forms.DataGridView();
            this.grpFiltre = new System.Windows.Forms.GroupBox();
            this.btnAfficher = new System.Windows.Forms.Button();
            this.cboAnnee = new System.Windows.Forms.ComboBox();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.grpTotaux.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDepensesParAnnee)).BeginInit();
            this.grpFiltre.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnFermer
            // 
            this.btnFermer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFermer.ForeColor = System.Drawing.Color.White;
            this.btnFermer.Location = new System.Drawing.Point(816, 494);
            this.btnFermer.Margin = new System.Windows.Forms.Padding(2);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(175, 32);
            this.btnFermer.TabIndex = 51;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = false;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // grpTotaux
            // 
            this.grpTotaux.Controls.Add(this.lblMoyenneDepenses);
            this.grpTotaux.Controls.Add(this.lblNombreDepenses);
            this.grpTotaux.Controls.Add(this.lblMontantTotal);
            this.grpTotaux.Location = new System.Drawing.Point(12, 426);
            this.grpTotaux.Name = "grpTotaux";
            this.grpTotaux.Size = new System.Drawing.Size(962, 63);
            this.grpTotaux.TabIndex = 50;
            this.grpTotaux.TabStop = false;
            // 
            // lblMoyenneDepenses
            // 
            this.lblMoyenneDepenses.AutoSize = true;
            this.lblMoyenneDepenses.Location = new System.Drawing.Point(705, 30);
            this.lblMoyenneDepenses.Name = "lblMoyenneDepenses";
            this.lblMoyenneDepenses.Size = new System.Drawing.Size(159, 16);
            this.lblMoyenneDepenses.TabIndex = 54;
            this.lblMoyenneDepenses.Text = "Moyenne des dépenses :";
            // 
            // lblNombreDepenses
            // 
            this.lblNombreDepenses.AutoSize = true;
            this.lblNombreDepenses.Location = new System.Drawing.Point(30, 30);
            this.lblNombreDepenses.Name = "lblNombreDepenses";
            this.lblNombreDepenses.Size = new System.Drawing.Size(131, 16);
            this.lblNombreDepenses.TabIndex = 52;
            this.lblNombreDepenses.Text = "Total des dépenses:";
            // 
            // lblMontantTotal
            // 
            this.lblMontantTotal.AutoSize = true;
            this.lblMontantTotal.Location = new System.Drawing.Point(411, 30);
            this.lblMontantTotal.Name = "lblMontantTotal";
            this.lblMontantTotal.Size = new System.Drawing.Size(88, 16);
            this.lblMontantTotal.TabIndex = 53;
            this.lblMontantTotal.Text = "Montant total :";
            // 
            // dgDepensesParAnnee
            // 
            this.dgDepensesParAnnee.AllowUserToAddRows = false;
            this.dgDepensesParAnnee.AllowUserToDeleteRows = false;
            this.dgDepensesParAnnee.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDepensesParAnnee.Location = new System.Drawing.Point(12, 144);
            this.dgDepensesParAnnee.Name = "dgDepensesParAnnee";
            this.dgDepensesParAnnee.ReadOnly = true;
            this.dgDepensesParAnnee.RowHeadersWidth = 51;
            this.dgDepensesParAnnee.RowTemplate.Height = 24;
            this.dgDepensesParAnnee.Size = new System.Drawing.Size(962, 276);
            this.dgDepensesParAnnee.TabIndex = 49;
            // 
            // grpFiltre
            // 
            this.grpFiltre.Controls.Add(this.btnAfficher);
            this.grpFiltre.Controls.Add(this.cboAnnee);
            this.grpFiltre.Controls.Add(this.lblAnnee);
            this.grpFiltre.Location = new System.Drawing.Point(12, 27);
            this.grpFiltre.Name = "grpFiltre";
            this.grpFiltre.Size = new System.Drawing.Size(962, 100);
            this.grpFiltre.TabIndex = 48;
            this.grpFiltre.TabStop = false;
            this.grpFiltre.Text = "Filtre";
            // 
            // btnAfficher
            // 
            this.btnAfficher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnAfficher.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAfficher.ForeColor = System.Drawing.Color.White;
            this.btnAfficher.Location = new System.Drawing.Point(234, 32);
            this.btnAfficher.Margin = new System.Windows.Forms.Padding(2);
            this.btnAfficher.Name = "btnAfficher";
            this.btnAfficher.Size = new System.Drawing.Size(175, 32);
            this.btnAfficher.TabIndex = 46;
            this.btnAfficher.Text = "Afficher";
            this.btnAfficher.UseVisualStyleBackColor = false;
            this.btnAfficher.Click += new System.EventHandler(this.btnAfficher_Click);
            // 
            // cboAnnee
            // 
            this.cboAnnee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAnnee.FormattingEnabled = true;
            this.cboAnnee.Location = new System.Drawing.Point(77, 38);
            this.cboAnnee.Name = "cboAnnee";
            this.cboAnnee.Size = new System.Drawing.Size(121, 24);
            this.cboAnnee.TabIndex = 1;
            // 
            // lblAnnee
            // 
            this.lblAnnee.AutoSize = true;
            this.lblAnnee.Location = new System.Drawing.Point(19, 41);
            this.lblAnnee.Name = "lblAnnee";
            this.lblAnnee.Size = new System.Drawing.Size(52, 16);
            this.lblAnnee.TabIndex = 0;
            this.lblAnnee.Text = "Année :";
            // 
            // frmRapportDepensesParAnnee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1007, 547);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.grpTotaux);
            this.Controls.Add(this.dgDepensesParAnnee);
            this.Controls.Add(this.grpFiltre);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmRapportDepensesParAnnee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapport des dépenses par annéee - Gestion de clubs de golfs";
            this.Load += new System.EventHandler(this.frmRapportDepensesParAnnee_Load);
            this.grpTotaux.ResumeLayout(false);
            this.grpTotaux.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDepensesParAnnee)).EndInit();
            this.grpFiltre.ResumeLayout(false);
            this.grpFiltre.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.GroupBox grpTotaux;
        private System.Windows.Forms.DataGridView dgDepensesParAnnee;
        private System.Windows.Forms.GroupBox grpFiltre;
        private System.Windows.Forms.Button btnAfficher;
        private System.Windows.Forms.ComboBox cboAnnee;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.Label lblMoyenneDepenses;
        private System.Windows.Forms.Label lblNombreDepenses;
        private System.Windows.Forms.Label lblMontantTotal;
    }
}