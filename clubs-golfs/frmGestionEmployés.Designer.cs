namespace clubs_golfs
{
    partial class frmGestionEmployes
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGestionEmployes));
            this.btnAjouterEmploye = new System.Windows.Forms.Button();
            this.btnModifierEmploye = new System.Windows.Forms.Button();
            this.btnSupprimerEmploye = new System.Windows.Forms.Button();
            this.employesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.lblTitre = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.btnActualiser = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            this.dgEmployes = new System.Windows.Forms.DataGridView();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.motDePasseDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nomDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.prenomDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sexeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ageDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noCiviqueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.villeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idProvinceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.codePostalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.telephoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.courrielDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cellulaireDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.salaireHoraireDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noTypeEmployeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.remarqueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.provincesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typesEmployeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.employesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgEmployes)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAjouterEmploye
            // 
            this.btnAjouterEmploye.Location = new System.Drawing.Point(820, 83);
            this.btnAjouterEmploye.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAjouterEmploye.Name = "btnAjouterEmploye";
            this.btnAjouterEmploye.Size = new System.Drawing.Size(164, 33);
            this.btnAjouterEmploye.TabIndex = 2;
            this.btnAjouterEmploye.Text = "Ajouter";
            this.btnAjouterEmploye.UseVisualStyleBackColor = true;
            this.btnAjouterEmploye.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifierEmploye
            // 
            this.btnModifierEmploye.Location = new System.Drawing.Point(28, 490);
            this.btnModifierEmploye.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnModifierEmploye.Name = "btnModifierEmploye";
            this.btnModifierEmploye.Size = new System.Drawing.Size(164, 30);
            this.btnModifierEmploye.TabIndex = 3;
            this.btnModifierEmploye.Text = "Modifier";
            this.btnModifierEmploye.UseVisualStyleBackColor = true;
            this.btnModifierEmploye.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimerEmploye
            // 
            this.btnSupprimerEmploye.Location = new System.Drawing.Point(248, 490);
            this.btnSupprimerEmploye.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSupprimerEmploye.Name = "btnSupprimerEmploye";
            this.btnSupprimerEmploye.Size = new System.Drawing.Size(164, 30);
            this.btnSupprimerEmploye.TabIndex = 4;
            this.btnSupprimerEmploye.Text = "Supprimer";
            this.btnSupprimerEmploye.UseVisualStyleBackColor = true;
            // 
            // employesBindingSource
            // 
            this.employesBindingSource.DataSource = typeof(clubs_golfs.Employes);
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitre.Location = new System.Drawing.Point(-6, 27);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(296, 37);
            this.lblTitre.TabIndex = 2;
            this.lblTitre.Text = "Liste des employés";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(164, 88);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(405, 22);
            this.txtRecherche.TabIndex = 0;
            this.txtRecherche.TextChanged += new System.EventHandler(this.txtRecherche_TextChanged);
            // 
            // btnActualiser
            // 
            this.btnActualiser.Location = new System.Drawing.Point(586, 83);
            this.btnActualiser.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(164, 33);
            this.btnActualiser.TabIndex = 1;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = true;
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.Location = new System.Drawing.Point(837, 490);
            this.btnFermer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(164, 30);
            this.btnFermer.TabIndex = 5;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            // 
            // dgEmployes
            // 
            this.dgEmployes.AutoGenerateColumns = false;
            this.dgEmployes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgEmployes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNo,
            this.motDePasseDataGridViewTextBoxColumn,
            this.nomDataGridViewTextBoxColumn,
            this.prenomDataGridViewTextBoxColumn,
            this.sexeDataGridViewTextBoxColumn,
            this.ageDataGridViewTextBoxColumn,
            this.noCiviqueDataGridViewTextBoxColumn,
            this.rueDataGridViewTextBoxColumn,
            this.villeDataGridViewTextBoxColumn,
            this.idProvinceDataGridViewTextBoxColumn,
            this.codePostalDataGridViewTextBoxColumn,
            this.telephoneDataGridViewTextBoxColumn,
            this.courrielDataGridViewTextBoxColumn,
            this.cellulaireDataGridViewTextBoxColumn,
            this.salaireHoraireDataGridViewTextBoxColumn,
            this.noTypeEmployeDataGridViewTextBoxColumn,
            this.remarqueDataGridViewTextBoxColumn,
            this.provincesDataGridViewTextBoxColumn,
            this.typesEmployeDataGridViewTextBoxColumn});
            this.dgEmployes.DataSource = this.employesBindingSource;
            this.dgEmployes.Location = new System.Drawing.Point(28, 141);
            this.dgEmployes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgEmployes.Name = "dgEmployes";
            this.dgEmployes.RowHeadersWidth = 62;
            this.dgEmployes.RowTemplate.Height = 28;
            this.dgEmployes.Size = new System.Drawing.Size(1011, 327);
            this.dgEmployes.TabIndex = 6;
            // 
            // colNo
            // 
            this.colNo.DataPropertyName = "No";
            this.colNo.HeaderText = "No";
            this.colNo.MinimumWidth = 6;
            this.colNo.Name = "colNo";
            this.colNo.Width = 125;
            // 
            // motDePasseDataGridViewTextBoxColumn
            // 
            this.motDePasseDataGridViewTextBoxColumn.DataPropertyName = "MotDePasse";
            this.motDePasseDataGridViewTextBoxColumn.HeaderText = "MotDePasse";
            this.motDePasseDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.motDePasseDataGridViewTextBoxColumn.Name = "motDePasseDataGridViewTextBoxColumn";
            this.motDePasseDataGridViewTextBoxColumn.Width = 125;
            // 
            // nomDataGridViewTextBoxColumn
            // 
            this.nomDataGridViewTextBoxColumn.DataPropertyName = "Nom";
            this.nomDataGridViewTextBoxColumn.HeaderText = "Nom";
            this.nomDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nomDataGridViewTextBoxColumn.Name = "nomDataGridViewTextBoxColumn";
            this.nomDataGridViewTextBoxColumn.Width = 125;
            // 
            // prenomDataGridViewTextBoxColumn
            // 
            this.prenomDataGridViewTextBoxColumn.DataPropertyName = "Prenom";
            this.prenomDataGridViewTextBoxColumn.HeaderText = "Prenom";
            this.prenomDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.prenomDataGridViewTextBoxColumn.Name = "prenomDataGridViewTextBoxColumn";
            this.prenomDataGridViewTextBoxColumn.Width = 125;
            // 
            // sexeDataGridViewTextBoxColumn
            // 
            this.sexeDataGridViewTextBoxColumn.DataPropertyName = "Sexe";
            this.sexeDataGridViewTextBoxColumn.HeaderText = "Sexe";
            this.sexeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.sexeDataGridViewTextBoxColumn.Name = "sexeDataGridViewTextBoxColumn";
            this.sexeDataGridViewTextBoxColumn.Width = 125;
            // 
            // ageDataGridViewTextBoxColumn
            // 
            this.ageDataGridViewTextBoxColumn.DataPropertyName = "Age";
            this.ageDataGridViewTextBoxColumn.HeaderText = "Age";
            this.ageDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ageDataGridViewTextBoxColumn.Name = "ageDataGridViewTextBoxColumn";
            this.ageDataGridViewTextBoxColumn.Width = 125;
            // 
            // noCiviqueDataGridViewTextBoxColumn
            // 
            this.noCiviqueDataGridViewTextBoxColumn.DataPropertyName = "NoCivique";
            this.noCiviqueDataGridViewTextBoxColumn.HeaderText = "NoCivique";
            this.noCiviqueDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.noCiviqueDataGridViewTextBoxColumn.Name = "noCiviqueDataGridViewTextBoxColumn";
            this.noCiviqueDataGridViewTextBoxColumn.Width = 125;
            // 
            // rueDataGridViewTextBoxColumn
            // 
            this.rueDataGridViewTextBoxColumn.DataPropertyName = "Rue";
            this.rueDataGridViewTextBoxColumn.HeaderText = "Rue";
            this.rueDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.rueDataGridViewTextBoxColumn.Name = "rueDataGridViewTextBoxColumn";
            this.rueDataGridViewTextBoxColumn.Width = 125;
            // 
            // villeDataGridViewTextBoxColumn
            // 
            this.villeDataGridViewTextBoxColumn.DataPropertyName = "Ville";
            this.villeDataGridViewTextBoxColumn.HeaderText = "Ville";
            this.villeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.villeDataGridViewTextBoxColumn.Name = "villeDataGridViewTextBoxColumn";
            this.villeDataGridViewTextBoxColumn.Width = 125;
            // 
            // idProvinceDataGridViewTextBoxColumn
            // 
            this.idProvinceDataGridViewTextBoxColumn.DataPropertyName = "IdProvince";
            this.idProvinceDataGridViewTextBoxColumn.HeaderText = "IdProvince";
            this.idProvinceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.idProvinceDataGridViewTextBoxColumn.Name = "idProvinceDataGridViewTextBoxColumn";
            this.idProvinceDataGridViewTextBoxColumn.Width = 125;
            // 
            // codePostalDataGridViewTextBoxColumn
            // 
            this.codePostalDataGridViewTextBoxColumn.DataPropertyName = "CodePostal";
            this.codePostalDataGridViewTextBoxColumn.HeaderText = "CodePostal";
            this.codePostalDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.codePostalDataGridViewTextBoxColumn.Name = "codePostalDataGridViewTextBoxColumn";
            this.codePostalDataGridViewTextBoxColumn.Width = 125;
            // 
            // telephoneDataGridViewTextBoxColumn
            // 
            this.telephoneDataGridViewTextBoxColumn.DataPropertyName = "Telephone";
            this.telephoneDataGridViewTextBoxColumn.HeaderText = "Telephone";
            this.telephoneDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.telephoneDataGridViewTextBoxColumn.Name = "telephoneDataGridViewTextBoxColumn";
            this.telephoneDataGridViewTextBoxColumn.Width = 125;
            // 
            // courrielDataGridViewTextBoxColumn
            // 
            this.courrielDataGridViewTextBoxColumn.DataPropertyName = "Courriel";
            this.courrielDataGridViewTextBoxColumn.HeaderText = "Courriel";
            this.courrielDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.courrielDataGridViewTextBoxColumn.Name = "courrielDataGridViewTextBoxColumn";
            this.courrielDataGridViewTextBoxColumn.Width = 125;
            // 
            // cellulaireDataGridViewTextBoxColumn
            // 
            this.cellulaireDataGridViewTextBoxColumn.DataPropertyName = "Cellulaire";
            this.cellulaireDataGridViewTextBoxColumn.HeaderText = "Cellulaire";
            this.cellulaireDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.cellulaireDataGridViewTextBoxColumn.Name = "cellulaireDataGridViewTextBoxColumn";
            this.cellulaireDataGridViewTextBoxColumn.Width = 125;
            // 
            // salaireHoraireDataGridViewTextBoxColumn
            // 
            this.salaireHoraireDataGridViewTextBoxColumn.DataPropertyName = "SalaireHoraire";
            this.salaireHoraireDataGridViewTextBoxColumn.HeaderText = "SalaireHoraire";
            this.salaireHoraireDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.salaireHoraireDataGridViewTextBoxColumn.Name = "salaireHoraireDataGridViewTextBoxColumn";
            this.salaireHoraireDataGridViewTextBoxColumn.Width = 125;
            // 
            // noTypeEmployeDataGridViewTextBoxColumn
            // 
            this.noTypeEmployeDataGridViewTextBoxColumn.DataPropertyName = "NoTypeEmploye";
            this.noTypeEmployeDataGridViewTextBoxColumn.HeaderText = "NoTypeEmploye";
            this.noTypeEmployeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.noTypeEmployeDataGridViewTextBoxColumn.Name = "noTypeEmployeDataGridViewTextBoxColumn";
            this.noTypeEmployeDataGridViewTextBoxColumn.Width = 125;
            // 
            // remarqueDataGridViewTextBoxColumn
            // 
            this.remarqueDataGridViewTextBoxColumn.DataPropertyName = "Remarque";
            this.remarqueDataGridViewTextBoxColumn.HeaderText = "Remarque";
            this.remarqueDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.remarqueDataGridViewTextBoxColumn.Name = "remarqueDataGridViewTextBoxColumn";
            this.remarqueDataGridViewTextBoxColumn.Width = 125;
            // 
            // provincesDataGridViewTextBoxColumn
            // 
            this.provincesDataGridViewTextBoxColumn.DataPropertyName = "Provinces";
            this.provincesDataGridViewTextBoxColumn.HeaderText = "Provinces";
            this.provincesDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.provincesDataGridViewTextBoxColumn.Name = "provincesDataGridViewTextBoxColumn";
            this.provincesDataGridViewTextBoxColumn.Width = 125;
            // 
            // typesEmployeDataGridViewTextBoxColumn
            // 
            this.typesEmployeDataGridViewTextBoxColumn.DataPropertyName = "TypesEmploye";
            this.typesEmployeDataGridViewTextBoxColumn.HeaderText = "TypesEmploye";
            this.typesEmployeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.typesEmployeDataGridViewTextBoxColumn.Name = "typesEmployeDataGridViewTextBoxColumn";
            this.typesEmployeDataGridViewTextBoxColumn.Width = 125;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(41, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 16);
            this.label1.TabIndex = 13;
            this.label1.Text = "Filter par nom :";
            // 
            // frmGestionEmployes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1082, 549);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.btnActualiser);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.dgEmployes);
            this.Controls.Add(this.btnSupprimerEmploye);
            this.Controls.Add(this.btnModifierEmploye);
            this.Controls.Add(this.btnAjouterEmploye);
            this.Controls.Add(this.lblTitre);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmGestionEmployes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des employés - club de golf";
            this.Load += new System.EventHandler(this.frmFicheEmployes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.employesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgEmployes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnAjouterEmploye;
        private System.Windows.Forms.Button btnModifierEmploye;
        private System.Windows.Forms.Button btnSupprimerEmploye;
        private System.Windows.Forms.BindingSource employesBindingSource;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Button btnActualiser;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.DataGridView dgEmployes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn motDePasseDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nomDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn prenomDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sexeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ageDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noCiviqueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn villeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn idProvinceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn codePostalDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn telephoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn courrielDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cellulaireDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn salaireHoraireDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noTypeEmployeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn remarqueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn provincesDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn typesEmployeDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label1;
    }
}