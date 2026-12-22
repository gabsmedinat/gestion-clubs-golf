namespace clubs_golfs
{
    partial class frmRapportDepensesParEmploye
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRapportDepensesParEmploye));
            this.btnFermer = new System.Windows.Forms.Button();
            this.grpTotaux = new System.Windows.Forms.GroupBox();
            this.lblDepensesMoyenne = new System.Windows.Forms.Label();
            this.lblMontantTotal = new System.Windows.Forms.Label();
            this.lblTotalDepenses = new System.Windows.Forms.Label();
            this.dgDepensesParEmployes = new System.Windows.Forms.DataGridView();
            this.grpFiltre = new System.Windows.Forms.GroupBox();
            this.btnAfficher = new System.Windows.Forms.Button();
            this.cboEmploye = new System.Windows.Forms.ComboBox();
            this.lblEmploye = new System.Windows.Forms.Label();
            this.grpTotaux.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDepensesParEmployes)).BeginInit();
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
            this.grpTotaux.Controls.Add(this.lblDepensesMoyenne);
            this.grpTotaux.Controls.Add(this.lblMontantTotal);
            this.grpTotaux.Controls.Add(this.lblTotalDepenses);
            this.grpTotaux.Location = new System.Drawing.Point(12, 426);
            this.grpTotaux.Name = "grpTotaux";
            this.grpTotaux.Size = new System.Drawing.Size(962, 50);
            this.grpTotaux.TabIndex = 50;
            this.grpTotaux.TabStop = false;
            // 
            // lblDepensesMoyenne
            // 
            this.lblDepensesMoyenne.AutoSize = true;
            this.lblDepensesMoyenne.Location = new System.Drawing.Point(468, 22);
            this.lblDepensesMoyenne.Name = "lblDepensesMoyenne";
            this.lblDepensesMoyenne.Size = new System.Drawing.Size(159, 16);
            this.lblDepensesMoyenne.TabIndex = 2;
            this.lblDepensesMoyenne.Text = "Moyenne des dépenses :";
            // 
            // lblMontantTotal
            // 
            this.lblMontantTotal.AutoSize = true;
            this.lblMontantTotal.Location = new System.Drawing.Point(246, 22);
            this.lblMontantTotal.Name = "lblMontantTotal";
            this.lblMontantTotal.Size = new System.Drawing.Size(88, 16);
            this.lblMontantTotal.TabIndex = 1;
            this.lblMontantTotal.Text = "Montant total :";
            // 
            // lblTotalDepenses
            // 
            this.lblTotalDepenses.AutoSize = true;
            this.lblTotalDepenses.Location = new System.Drawing.Point(18, 22);
            this.lblTotalDepenses.Name = "lblTotalDepenses";
            this.lblTotalDepenses.Size = new System.Drawing.Size(131, 16);
            this.lblTotalDepenses.TabIndex = 0;
            this.lblTotalDepenses.Text = "Total des dépenses:";
            // 
            // dgDepensesParEmployes
            // 
            this.dgDepensesParEmployes.AllowUserToAddRows = false;
            this.dgDepensesParEmployes.AllowUserToDeleteRows = false;
            this.dgDepensesParEmployes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDepensesParEmployes.Location = new System.Drawing.Point(12, 144);
            this.dgDepensesParEmployes.Name = "dgDepensesParEmployes";
            this.dgDepensesParEmployes.ReadOnly = true;
            this.dgDepensesParEmployes.RowHeadersWidth = 51;
            this.dgDepensesParEmployes.RowTemplate.Height = 24;
            this.dgDepensesParEmployes.Size = new System.Drawing.Size(962, 276);
            this.dgDepensesParEmployes.TabIndex = 49;
            // 
            // grpFiltre
            // 
            this.grpFiltre.Controls.Add(this.btnAfficher);
            this.grpFiltre.Controls.Add(this.cboEmploye);
            this.grpFiltre.Controls.Add(this.lblEmploye);
            this.grpFiltre.Location = new System.Drawing.Point(12, 27);
            this.grpFiltre.Name = "grpFiltre";
            this.grpFiltre.Size = new System.Drawing.Size(701, 100);
            this.grpFiltre.TabIndex = 48;
            this.grpFiltre.TabStop = false;
            this.grpFiltre.Text = "Filtre";
            // 
            // btnAfficher
            // 
            this.btnAfficher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnAfficher.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAfficher.ForeColor = System.Drawing.Color.White;
            this.btnAfficher.Location = new System.Drawing.Point(512, 32);
            this.btnAfficher.Margin = new System.Windows.Forms.Padding(2);
            this.btnAfficher.Name = "btnAfficher";
            this.btnAfficher.Size = new System.Drawing.Size(175, 32);
            this.btnAfficher.TabIndex = 46;
            this.btnAfficher.Text = "Afficher";
            this.btnAfficher.UseVisualStyleBackColor = false;
            this.btnAfficher.Click += new System.EventHandler(this.btnAfficher_Click);
            // 
            // cboEmploye
            // 
            this.cboEmploye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEmploye.FormattingEnabled = true;
            this.cboEmploye.Location = new System.Drawing.Point(88, 38);
            this.cboEmploye.Name = "cboEmploye";
            this.cboEmploye.Size = new System.Drawing.Size(390, 24);
            this.cboEmploye.TabIndex = 1;
            // 
            // lblEmploye
            // 
            this.lblEmploye.AutoSize = true;
            this.lblEmploye.Location = new System.Drawing.Point(19, 41);
            this.lblEmploye.Name = "lblEmploye";
            this.lblEmploye.Size = new System.Drawing.Size(67, 16);
            this.lblEmploye.TabIndex = 0;
            this.lblEmploye.Text = "Employé :";
            // 
            // frmRapportDepensesParEmploye
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 536);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.grpTotaux);
            this.Controls.Add(this.dgDepensesParEmployes);
            this.Controls.Add(this.grpFiltre);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmRapportDepensesParEmploye";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmDepensesParEmploye";
            this.Load += new System.EventHandler(this.frmRapportDepensesParEmploye_Load);
            this.grpTotaux.ResumeLayout(false);
            this.grpTotaux.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDepensesParEmployes)).EndInit();
            this.grpFiltre.ResumeLayout(false);
            this.grpFiltre.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.GroupBox grpTotaux;
        private System.Windows.Forms.Label lblMontantTotal;
        private System.Windows.Forms.Label lblTotalDepenses;
        private System.Windows.Forms.DataGridView dgDepensesParEmployes;
        private System.Windows.Forms.GroupBox grpFiltre;
        private System.Windows.Forms.Button btnAfficher;
        private System.Windows.Forms.ComboBox cboEmploye;
        private System.Windows.Forms.Label lblEmploye;
        private System.Windows.Forms.Label lblDepensesMoyenne;
    }
}