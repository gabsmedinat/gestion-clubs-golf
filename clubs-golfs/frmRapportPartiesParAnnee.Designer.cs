namespace clubs_golfs
{
    partial class frmRapportPartiesParAnnee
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRapportPartiesParAnnee));
            this.grpFiltre = new System.Windows.Forms.GroupBox();
            this.btnAfficher = new System.Windows.Forms.Button();
            this.cboAnnee = new System.Windows.Forms.ComboBox();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.dgParties = new System.Windows.Forms.DataGridView();
            this.grpTotaux = new System.Windows.Forms.GroupBox();
            this.lblTotalTrous = new System.Windows.Forms.Label();
            this.lblTotalParties = new System.Windows.Forms.Label();
            this.btnFermer = new System.Windows.Forms.Button();
            this.grpFiltre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgParties)).BeginInit();
            this.grpTotaux.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpFiltre
            // 
            this.grpFiltre.Controls.Add(this.btnAfficher);
            this.grpFiltre.Controls.Add(this.cboAnnee);
            this.grpFiltre.Controls.Add(this.lblAnnee);
            this.grpFiltre.Location = new System.Drawing.Point(12, 22);
            this.grpFiltre.Name = "grpFiltre";
            this.grpFiltre.Size = new System.Drawing.Size(962, 100);
            this.grpFiltre.TabIndex = 0;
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
            // dgParties
            // 
            this.dgParties.AllowUserToAddRows = false;
            this.dgParties.AllowUserToDeleteRows = false;
            this.dgParties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgParties.Location = new System.Drawing.Point(12, 128);
            this.dgParties.Name = "dgParties";
            this.dgParties.ReadOnly = true;
            this.dgParties.RowHeadersWidth = 51;
            this.dgParties.RowTemplate.Height = 24;
            this.dgParties.Size = new System.Drawing.Size(962, 276);
            this.dgParties.TabIndex = 1;
            // 
            // grpTotaux
            // 
            this.grpTotaux.Controls.Add(this.lblTotalTrous);
            this.grpTotaux.Controls.Add(this.lblTotalParties);
            this.grpTotaux.Location = new System.Drawing.Point(12, 410);
            this.grpTotaux.Name = "grpTotaux";
            this.grpTotaux.Size = new System.Drawing.Size(962, 51);
            this.grpTotaux.TabIndex = 2;
            this.grpTotaux.TabStop = false;
            // 
            // lblTotalTrous
            // 
            this.lblTotalTrous.AutoSize = true;
            this.lblTotalTrous.Location = new System.Drawing.Point(306, 22);
            this.lblTotalTrous.Name = "lblTotalTrous";
            this.lblTotalTrous.Size = new System.Drawing.Size(102, 16);
            this.lblTotalTrous.TabIndex = 1;
            this.lblTotalTrous.Text = "Total des trous :";
            // 
            // lblTotalParties
            // 
            this.lblTotalParties.AutoSize = true;
            this.lblTotalParties.Location = new System.Drawing.Point(18, 22);
            this.lblTotalParties.Name = "lblTotalParties";
            this.lblTotalParties.Size = new System.Drawing.Size(114, 16);
            this.lblTotalParties.TabIndex = 0;
            this.lblTotalParties.Text = "Total des parties :";
            // 
            // btnFermer
            // 
            this.btnFermer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFermer.ForeColor = System.Drawing.Color.White;
            this.btnFermer.Location = new System.Drawing.Point(799, 476);
            this.btnFermer.Margin = new System.Windows.Forms.Padding(2);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(175, 32);
            this.btnFermer.TabIndex = 47;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = false;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // frmRapportPartiesParAnnee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 519);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.grpTotaux);
            this.Controls.Add(this.dgParties);
            this.Controls.Add(this.grpFiltre);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmRapportPartiesParAnnee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapport des parties jouées par année - Gestion de Clubs de golf";
            this.Load += new System.EventHandler(this.frmRapportPartiesParAnnee_Load);
            this.grpFiltre.ResumeLayout(false);
            this.grpFiltre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgParties)).EndInit();
            this.grpTotaux.ResumeLayout(false);
            this.grpTotaux.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grpFiltre;
        private System.Windows.Forms.ComboBox cboAnnee;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.Button btnAfficher;
        private System.Windows.Forms.DataGridView dgParties;
        private System.Windows.Forms.GroupBox grpTotaux;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.Label lblTotalTrous;
        private System.Windows.Forms.Label lblTotalParties;
    }
}