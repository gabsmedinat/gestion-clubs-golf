namespace clubs_golfs
{
    partial class frmRapportPartiesJoueesParTerrain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRapportPartiesJoueesParTerrain));
            this.btnFermer = new System.Windows.Forms.Button();
            this.grpTotaux = new System.Windows.Forms.GroupBox();
            this.lblPointageMoyen = new System.Windows.Forms.Label();
            this.lblTotalPointage = new System.Windows.Forms.Label();
            this.lblTotalParties = new System.Windows.Forms.Label();
            this.dgPartiesParTerrain = new System.Windows.Forms.DataGridView();
            this.grpFiltre = new System.Windows.Forms.GroupBox();
            this.btnAfficher = new System.Windows.Forms.Button();
            this.cboTerrain = new System.Windows.Forms.ComboBox();
            this.lblTerrain = new System.Windows.Forms.Label();
            this.grpTotaux.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPartiesParTerrain)).BeginInit();
            this.grpFiltre.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnFermer
            // 
            this.btnFermer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFermer.ForeColor = System.Drawing.Color.White;
            this.btnFermer.Location = new System.Drawing.Point(816, 492);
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
            this.grpTotaux.Controls.Add(this.lblPointageMoyen);
            this.grpTotaux.Controls.Add(this.lblTotalPointage);
            this.grpTotaux.Controls.Add(this.lblTotalParties);
            this.grpTotaux.Location = new System.Drawing.Point(12, 424);
            this.grpTotaux.Name = "grpTotaux";
            this.grpTotaux.Size = new System.Drawing.Size(962, 50);
            this.grpTotaux.TabIndex = 50;
            this.grpTotaux.TabStop = false;
            // 
            // lblPointageMoyen
            // 
            this.lblPointageMoyen.AutoSize = true;
            this.lblPointageMoyen.Location = new System.Drawing.Point(616, 22);
            this.lblPointageMoyen.Name = "lblPointageMoyen";
            this.lblPointageMoyen.Size = new System.Drawing.Size(111, 16);
            this.lblPointageMoyen.TabIndex = 2;
            this.lblPointageMoyen.Text = "Pointage moyen :";
            // 
            // lblTotalPointage
            // 
            this.lblTotalPointage.AutoSize = true;
            this.lblTotalPointage.Location = new System.Drawing.Point(311, 22);
            this.lblTotalPointage.Name = "lblTotalPointage";
            this.lblTotalPointage.Size = new System.Drawing.Size(109, 16);
            this.lblTotalPointage.TabIndex = 1;
            this.lblTotalPointage.Text = "Total des points :";
            // 
            // lblTotalParties
            // 
            this.lblTotalParties.AutoSize = true;
            this.lblTotalParties.Location = new System.Drawing.Point(18, 22);
            this.lblTotalParties.Name = "lblTotalParties";
            this.lblTotalParties.Size = new System.Drawing.Size(169, 16);
            this.lblTotalParties.TabIndex = 0;
            this.lblTotalParties.Text = "Nombre de parties jouées :";
            // 
            // dgPartiesParTerrain
            // 
            this.dgPartiesParTerrain.AllowUserToAddRows = false;
            this.dgPartiesParTerrain.AllowUserToDeleteRows = false;
            this.dgPartiesParTerrain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgPartiesParTerrain.Location = new System.Drawing.Point(12, 142);
            this.dgPartiesParTerrain.Name = "dgPartiesParTerrain";
            this.dgPartiesParTerrain.ReadOnly = true;
            this.dgPartiesParTerrain.RowHeadersWidth = 51;
            this.dgPartiesParTerrain.RowTemplate.Height = 24;
            this.dgPartiesParTerrain.Size = new System.Drawing.Size(962, 276);
            this.dgPartiesParTerrain.TabIndex = 49;
            // 
            // grpFiltre
            // 
            this.grpFiltre.Controls.Add(this.btnAfficher);
            this.grpFiltre.Controls.Add(this.cboTerrain);
            this.grpFiltre.Controls.Add(this.lblTerrain);
            this.grpFiltre.Location = new System.Drawing.Point(12, 25);
            this.grpFiltre.Name = "grpFiltre";
            this.grpFiltre.Size = new System.Drawing.Size(658, 100);
            this.grpFiltre.TabIndex = 48;
            this.grpFiltre.TabStop = false;
            this.grpFiltre.Text = "Filtre";
            // 
            // btnAfficher
            // 
            this.btnAfficher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnAfficher.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAfficher.ForeColor = System.Drawing.Color.White;
            this.btnAfficher.Location = new System.Drawing.Point(463, 32);
            this.btnAfficher.Margin = new System.Windows.Forms.Padding(2);
            this.btnAfficher.Name = "btnAfficher";
            this.btnAfficher.Size = new System.Drawing.Size(175, 32);
            this.btnAfficher.TabIndex = 46;
            this.btnAfficher.Text = "Afficher";
            this.btnAfficher.UseVisualStyleBackColor = false;
            this.btnAfficher.Click += new System.EventHandler(this.btnAfficher_Click);
            // 
            // cboTerrain
            // 
            this.cboTerrain.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTerrain.FormattingEnabled = true;
            this.cboTerrain.Location = new System.Drawing.Point(96, 38);
            this.cboTerrain.Name = "cboTerrain";
            this.cboTerrain.Size = new System.Drawing.Size(308, 24);
            this.cboTerrain.TabIndex = 1;
            // 
            // lblTerrain
            // 
            this.lblTerrain.AutoSize = true;
            this.lblTerrain.Location = new System.Drawing.Point(19, 41);
            this.lblTerrain.Name = "lblTerrain";
            this.lblTerrain.Size = new System.Drawing.Size(56, 16);
            this.lblTerrain.TabIndex = 0;
            this.lblTerrain.Text = "Terrain :";
            // 
            // frmRapportPartiesJoueesParTerrain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1009, 536);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.grpTotaux);
            this.Controls.Add(this.dgPartiesParTerrain);
            this.Controls.Add(this.grpFiltre);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmRapportPartiesJoueesParTerrain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapport des parties jouées par terrain - Gestion de clubs de golfs";
            this.Load += new System.EventHandler(this.frmRapportPartiesJoueesParTerrain_Load);
            this.grpTotaux.ResumeLayout(false);
            this.grpTotaux.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPartiesParTerrain)).EndInit();
            this.grpFiltre.ResumeLayout(false);
            this.grpFiltre.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.GroupBox grpTotaux;
        private System.Windows.Forms.Label lblTotalPointage;
        private System.Windows.Forms.Label lblTotalParties;
        private System.Windows.Forms.DataGridView dgPartiesParTerrain;
        private System.Windows.Forms.GroupBox grpFiltre;
        private System.Windows.Forms.Button btnAfficher;
        private System.Windows.Forms.ComboBox cboTerrain;
        private System.Windows.Forms.Label lblTerrain;
        private System.Windows.Forms.Label lblPointageMoyen;
    }
}