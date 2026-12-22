namespace clubs_golfs
{
    partial class frmRapportDepensesParAbonnement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRapportDepensesParAbonnement));
            this.btnFermer = new System.Windows.Forms.Button();
            this.grpTotaux = new System.Windows.Forms.GroupBox();
            this.lblMoyenneDepense = new System.Windows.Forms.Label();
            this.lblTotalDepenses = new System.Windows.Forms.Label();
            this.lblNbrDepensesParAbo = new System.Windows.Forms.Label();
            this.dgDepensesParAbonnement = new System.Windows.Forms.DataGridView();
            this.grpFiltre = new System.Windows.Forms.GroupBox();
            this.btnAfficher = new System.Windows.Forms.Button();
            this.cboAbonnement = new System.Windows.Forms.ComboBox();
            this.lblAbonnement = new System.Windows.Forms.Label();
            this.grpTotaux.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDepensesParAbonnement)).BeginInit();
            this.grpFiltre.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnFermer
            // 
            this.btnFermer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFermer.ForeColor = System.Drawing.Color.White;
            this.btnFermer.Location = new System.Drawing.Point(816, 509);
            this.btnFermer.Margin = new System.Windows.Forms.Padding(2);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(175, 32);
            this.btnFermer.TabIndex = 51;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = false;
            // 
            // grpTotaux
            // 
            this.grpTotaux.Controls.Add(this.lblMoyenneDepense);
            this.grpTotaux.Controls.Add(this.lblTotalDepenses);
            this.grpTotaux.Controls.Add(this.lblNbrDepensesParAbo);
            this.grpTotaux.Location = new System.Drawing.Point(12, 441);
            this.grpTotaux.Name = "grpTotaux";
            this.grpTotaux.Size = new System.Drawing.Size(962, 50);
            this.grpTotaux.TabIndex = 50;
            this.grpTotaux.TabStop = false;
            // 
            // lblMoyenneDepense
            // 
            this.lblMoyenneDepense.AutoSize = true;
            this.lblMoyenneDepense.Location = new System.Drawing.Point(731, 22);
            this.lblMoyenneDepense.Name = "lblMoyenneDepense";
            this.lblMoyenneDepense.Size = new System.Drawing.Size(159, 16);
            this.lblMoyenneDepense.TabIndex = 2;
            this.lblMoyenneDepense.Text = "Moyenne des dépenses :";
            // 
            // lblTotalDepenses
            // 
            this.lblTotalDepenses.AutoSize = true;
            this.lblTotalDepenses.Location = new System.Drawing.Point(376, 22);
            this.lblTotalDepenses.Name = "lblTotalDepenses";
            this.lblTotalDepenses.Size = new System.Drawing.Size(178, 16);
            this.lblTotalDepenses.TabIndex = 1;
            this.lblTotalDepenses.Text = "Montant total des dépenses :";
            // 
            // lblNbrDepensesParAbo
            // 
            this.lblNbrDepensesParAbo.AutoSize = true;
            this.lblNbrDepensesParAbo.Location = new System.Drawing.Point(18, 22);
            this.lblNbrDepensesParAbo.Name = "lblNbrDepensesParAbo";
            this.lblNbrDepensesParAbo.Size = new System.Drawing.Size(145, 16);
            this.lblNbrDepensesParAbo.TabIndex = 0;
            this.lblNbrDepensesParAbo.Text = "Nombre de dépenses :";
            // 
            // dgDepensesParAbonnement
            // 
            this.dgDepensesParAbonnement.AllowUserToAddRows = false;
            this.dgDepensesParAbonnement.AllowUserToDeleteRows = false;
            this.dgDepensesParAbonnement.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDepensesParAbonnement.Location = new System.Drawing.Point(12, 159);
            this.dgDepensesParAbonnement.Name = "dgDepensesParAbonnement";
            this.dgDepensesParAbonnement.ReadOnly = true;
            this.dgDepensesParAbonnement.RowHeadersWidth = 51;
            this.dgDepensesParAbonnement.RowTemplate.Height = 24;
            this.dgDepensesParAbonnement.Size = new System.Drawing.Size(962, 276);
            this.dgDepensesParAbonnement.TabIndex = 49;
            // 
            // grpFiltre
            // 
            this.grpFiltre.Controls.Add(this.btnAfficher);
            this.grpFiltre.Controls.Add(this.cboAbonnement);
            this.grpFiltre.Controls.Add(this.lblAbonnement);
            this.grpFiltre.Location = new System.Drawing.Point(12, 24);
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
            this.btnAfficher.Location = new System.Drawing.Point(577, 27);
            this.btnAfficher.Margin = new System.Windows.Forms.Padding(2);
            this.btnAfficher.Name = "btnAfficher";
            this.btnAfficher.Size = new System.Drawing.Size(175, 32);
            this.btnAfficher.TabIndex = 46;
            this.btnAfficher.Text = "Afficher";
            this.btnAfficher.UseVisualStyleBackColor = false;
            this.btnAfficher.Click += new System.EventHandler(this.btnAfficher_Click);
            // 
            // cboAbonnement
            // 
            this.cboAbonnement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAbonnement.FormattingEnabled = true;
            this.cboAbonnement.Location = new System.Drawing.Point(132, 33);
            this.cboAbonnement.Name = "cboAbonnement";
            this.cboAbonnement.Size = new System.Drawing.Size(377, 24);
            this.cboAbonnement.TabIndex = 1;
            // 
            // lblAbonnement
            // 
            this.lblAbonnement.AutoSize = true;
            this.lblAbonnement.Location = new System.Drawing.Point(19, 41);
            this.lblAbonnement.Name = "lblAbonnement";
            this.lblAbonnement.Size = new System.Drawing.Size(89, 16);
            this.lblAbonnement.TabIndex = 0;
            this.lblAbonnement.Text = "Abonnement :";
            // 
            // frmRapportDepensesParAbonnement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(997, 553);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.grpTotaux);
            this.Controls.Add(this.dgDepensesParAbonnement);
            this.Controls.Add(this.grpFiltre);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmRapportDepensesParAbonnement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapport des dépenses par abonnement - Gestion de clubs de golf";
            this.Load += new System.EventHandler(this.frmRapportDepensesParAbonnement_Load);
            this.grpTotaux.ResumeLayout(false);
            this.grpTotaux.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDepensesParAbonnement)).EndInit();
            this.grpFiltre.ResumeLayout(false);
            this.grpFiltre.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.GroupBox grpTotaux;
        private System.Windows.Forms.Label lblNbrDepensesParAbo;
        private System.Windows.Forms.DataGridView dgDepensesParAbonnement;
        private System.Windows.Forms.GroupBox grpFiltre;
        private System.Windows.Forms.Button btnAfficher;
        private System.Windows.Forms.ComboBox cboAbonnement;
        private System.Windows.Forms.Label lblAbonnement;
        private System.Windows.Forms.Label lblTotalDepenses;
        private System.Windows.Forms.Label lblMoyenneDepense;
    }
}