namespace clubs_golfs
{
    partial class frmRapportPartiesAbonnement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRapportPartiesAbonnement));
            this.grpCriteres = new System.Windows.Forms.GroupBox();
            this.grpRSelect = new System.Windows.Forms.GroupBox();
            this.btnRechercher = new System.Windows.Forms.Button();
            this.cboAbonnement = new System.Windows.Forms.ComboBox();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.lblAbonnementTrouve = new System.Windows.Forms.Label();
            this.lblRechercher = new System.Windows.Forms.Label();
            this.grpSommaire = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtStatut = new System.Windows.Forms.TextBox();
            this.txtDernierReabonnement = new System.Windows.Forms.TextBox();
            this.txtDateAbonnement = new System.Windows.Forms.TextBox();
            this.txtTypeAbonnement = new System.Windows.Forms.TextBox();
            this.txtNomComplet = new System.Windows.Forms.TextBox();
            this.txtIdAbonnement = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblDateAbonnement = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblIdAbonne = new System.Windows.Forms.Label();
            this.grpHistorique = new System.Windows.Forms.GroupBox();
            this.dgParties = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.lblTotalParties = new System.Windows.Forms.Label();
            this.lblTotalTrous = new System.Windows.Forms.Label();
            this.btnFermer = new System.Windows.Forms.Button();
            this.grpCriteres.SuspendLayout();
            this.grpRSelect.SuspendLayout();
            this.grpSommaire.SuspendLayout();
            this.grpHistorique.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgParties)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCriteres
            // 
            this.grpCriteres.Controls.Add(this.grpRSelect);
            this.grpCriteres.Location = new System.Drawing.Point(27, 12);
            this.grpCriteres.Name = "grpCriteres";
            this.grpCriteres.Size = new System.Drawing.Size(997, 140);
            this.grpCriteres.TabIndex = 0;
            this.grpCriteres.TabStop = false;
            this.grpCriteres.Text = "Critères de sélection";
            // 
            // grpRSelect
            // 
            this.grpRSelect.Controls.Add(this.btnRechercher);
            this.grpRSelect.Controls.Add(this.cboAbonnement);
            this.grpRSelect.Controls.Add(this.txtRecherche);
            this.grpRSelect.Controls.Add(this.lblAbonnementTrouve);
            this.grpRSelect.Controls.Add(this.lblRechercher);
            this.grpRSelect.Location = new System.Drawing.Point(20, 21);
            this.grpRSelect.Name = "grpRSelect";
            this.grpRSelect.Size = new System.Drawing.Size(952, 106);
            this.grpRSelect.TabIndex = 1;
            this.grpRSelect.TabStop = false;
            this.grpRSelect.Text = "Recherche et sélection de l\'abonné(e) principal(e)";
            // 
            // btnRechercher
            // 
            this.btnRechercher.BackColor = System.Drawing.Color.Gray;
            this.btnRechercher.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRechercher.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnRechercher.Location = new System.Drawing.Point(523, 17);
            this.btnRechercher.Margin = new System.Windows.Forms.Padding(2);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new System.Drawing.Size(175, 32);
            this.btnRechercher.TabIndex = 45;
            this.btnRechercher.Text = "Rechercher";
            this.btnRechercher.UseVisualStyleBackColor = false;
            this.btnRechercher.Click += new System.EventHandler(this.btnRechercher_Click);
            // 
            // cboAbonnement
            // 
            this.cboAbonnement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAbonnement.FormattingEnabled = true;
            this.cboAbonnement.Location = new System.Drawing.Point(208, 68);
            this.cboAbonnement.Name = "cboAbonnement";
            this.cboAbonnement.Size = new System.Drawing.Size(490, 24);
            this.cboAbonnement.TabIndex = 3;
            this.cboAbonnement.SelectedIndexChanged += new System.EventHandler(this.cboAbonnement_SelectedIndexChanged);
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(207, 27);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(211, 22);
            this.txtRecherche.TabIndex = 2;
            this.txtRecherche.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtRecherche_KeyDown);
            // 
            // lblAbonnementTrouve
            // 
            this.lblAbonnementTrouve.AutoSize = true;
            this.lblAbonnementTrouve.Location = new System.Drawing.Point(26, 76);
            this.lblAbonnementTrouve.Name = "lblAbonnementTrouve";
            this.lblAbonnementTrouve.Size = new System.Drawing.Size(129, 16);
            this.lblAbonnementTrouve.TabIndex = 1;
            this.lblAbonnementTrouve.Text = "Abonnement trouvé :";
            // 
            // lblRechercher
            // 
            this.lblRechercher.AutoSize = true;
            this.lblRechercher.Location = new System.Drawing.Point(26, 33);
            this.lblRechercher.Name = "lblRechercher";
            this.lblRechercher.Size = new System.Drawing.Size(175, 16);
            this.lblRechercher.TabIndex = 0;
            this.lblRechercher.Text = "Rechercher par ID ou Nom : ";
            // 
            // grpSommaire
            // 
            this.grpSommaire.Controls.Add(this.label3);
            this.grpSommaire.Controls.Add(this.txtStatut);
            this.grpSommaire.Controls.Add(this.txtDernierReabonnement);
            this.grpSommaire.Controls.Add(this.txtDateAbonnement);
            this.grpSommaire.Controls.Add(this.txtTypeAbonnement);
            this.grpSommaire.Controls.Add(this.txtNomComplet);
            this.grpSommaire.Controls.Add(this.txtIdAbonnement);
            this.grpSommaire.Controls.Add(this.label4);
            this.grpSommaire.Controls.Add(this.lblDateAbonnement);
            this.grpSommaire.Controls.Add(this.label1);
            this.grpSommaire.Controls.Add(this.label2);
            this.grpSommaire.Controls.Add(this.lblIdAbonne);
            this.grpSommaire.Location = new System.Drawing.Point(27, 173);
            this.grpSommaire.Name = "grpSommaire";
            this.grpSommaire.Size = new System.Drawing.Size(997, 141);
            this.grpSommaire.TabIndex = 1;
            this.grpSommaire.TabStop = false;
            this.grpSommaire.Text = "Sommaire de l\'abonnement : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(776, 109);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "Statut :";
            // 
            // txtStatut
            // 
            this.txtStatut.Location = new System.Drawing.Point(842, 106);
            this.txtStatut.Name = "txtStatut";
            this.txtStatut.ReadOnly = true;
            this.txtStatut.Size = new System.Drawing.Size(107, 22);
            this.txtStatut.TabIndex = 11;
            // 
            // txtDernierReabonnement
            // 
            this.txtDernierReabonnement.Location = new System.Drawing.Point(530, 103);
            this.txtDernierReabonnement.Name = "txtDernierReabonnement";
            this.txtDernierReabonnement.ReadOnly = true;
            this.txtDernierReabonnement.Size = new System.Drawing.Size(175, 22);
            this.txtDernierReabonnement.TabIndex = 10;
            // 
            // txtDateAbonnement
            // 
            this.txtDateAbonnement.Location = new System.Drawing.Point(155, 103);
            this.txtDateAbonnement.Name = "txtDateAbonnement";
            this.txtDateAbonnement.ReadOnly = true;
            this.txtDateAbonnement.Size = new System.Drawing.Size(124, 22);
            this.txtDateAbonnement.TabIndex = 9;
            // 
            // txtTypeAbonnement
            // 
            this.txtTypeAbonnement.Location = new System.Drawing.Point(161, 59);
            this.txtTypeAbonnement.Name = "txtTypeAbonnement";
            this.txtTypeAbonnement.ReadOnly = true;
            this.txtTypeAbonnement.Size = new System.Drawing.Size(347, 22);
            this.txtTypeAbonnement.TabIndex = 8;
            // 
            // txtNomComplet
            // 
            this.txtNomComplet.Location = new System.Drawing.Point(471, 15);
            this.txtNomComplet.Name = "txtNomComplet";
            this.txtNomComplet.ReadOnly = true;
            this.txtNomComplet.Size = new System.Drawing.Size(283, 22);
            this.txtNomComplet.TabIndex = 7;
            // 
            // txtIdAbonnement
            // 
            this.txtIdAbonnement.Location = new System.Drawing.Point(100, 22);
            this.txtIdAbonnement.Name = "txtIdAbonnement";
            this.txtIdAbonnement.ReadOnly = true;
            this.txtIdAbonnement.Size = new System.Drawing.Size(212, 22);
            this.txtIdAbonnement.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(377, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Date de réabonnement :";
            // 
            // lblDateAbonnement
            // 
            this.lblDateAbonnement.AutoSize = true;
            this.lblDateAbonnement.Location = new System.Drawing.Point(17, 110);
            this.lblDateAbonnement.Name = "lblDateAbonnement";
            this.lblDateAbonnement.Size = new System.Drawing.Size(131, 16);
            this.lblDateAbonnement.TabIndex = 3;
            this.lblDateAbonnement.Text = "Date d\'abonnement :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Type d\'abonnement  :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(371, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nom complet :";
            // 
            // lblIdAbonne
            // 
            this.lblIdAbonne.AutoSize = true;
            this.lblIdAbonne.Location = new System.Drawing.Point(17, 22);
            this.lblIdAbonne.Name = "lblIdAbonne";
            this.lblIdAbonne.Size = new System.Drawing.Size(76, 16);
            this.lblIdAbonne.TabIndex = 0;
            this.lblIdAbonne.Text = "ID Abonné :";
            // 
            // grpHistorique
            // 
            this.grpHistorique.Controls.Add(this.dgParties);
            this.grpHistorique.Location = new System.Drawing.Point(27, 347);
            this.grpHistorique.Name = "grpHistorique";
            this.grpHistorique.Size = new System.Drawing.Size(997, 215);
            this.grpHistorique.TabIndex = 2;
            this.grpHistorique.TabStop = false;
            this.grpHistorique.Text = "Historique des parties jouées";
            // 
            // dgParties
            // 
            this.dgParties.AllowUserToAddRows = false;
            this.dgParties.AllowUserToDeleteRows = false;
            this.dgParties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgParties.Location = new System.Drawing.Point(20, 42);
            this.dgParties.Name = "dgParties";
            this.dgParties.ReadOnly = true;
            this.dgParties.RowHeadersWidth = 51;
            this.dgParties.RowTemplate.Height = 24;
            this.dgParties.Size = new System.Drawing.Size(952, 149);
            this.dgParties.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // lblTotalParties
            // 
            this.lblTotalParties.AutoSize = true;
            this.lblTotalParties.Location = new System.Drawing.Point(24, 576);
            this.lblTotalParties.Name = "lblTotalParties";
            this.lblTotalParties.Size = new System.Drawing.Size(114, 16);
            this.lblTotalParties.TabIndex = 4;
            this.lblTotalParties.Text = "Total des parties :";
            // 
            // lblTotalTrous
            // 
            this.lblTotalTrous.AutoSize = true;
            this.lblTotalTrous.Location = new System.Drawing.Point(269, 576);
            this.lblTotalTrous.Name = "lblTotalTrous";
            this.lblTotalTrous.Size = new System.Drawing.Size(138, 16);
            this.lblTotalTrous.TabIndex = 7;
            this.lblTotalTrous.Text = "Total des trous joués :";
            // 
            // btnFermer
            // 
            this.btnFermer.BackColor = System.Drawing.Color.Gray;
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFermer.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnFermer.Location = new System.Drawing.Point(816, 567);
            this.btnFermer.Margin = new System.Windows.Forms.Padding(2);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(208, 38);
            this.btnFermer.TabIndex = 48;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = false;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // frmRapportPartiesAbonnement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1057, 626);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.lblTotalTrous);
            this.Controls.Add(this.lblTotalParties);
            this.Controls.Add(this.grpHistorique);
            this.Controls.Add(this.grpSommaire);
            this.Controls.Add(this.grpCriteres);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmRapportPartiesAbonnement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rapport des parties jouées par abonnement - Club de golf";
            this.Load += new System.EventHandler(this.frmRapportPartiesAbonnement_Load);
            this.grpCriteres.ResumeLayout(false);
            this.grpRSelect.ResumeLayout(false);
            this.grpRSelect.PerformLayout();
            this.grpSommaire.ResumeLayout(false);
            this.grpSommaire.PerformLayout();
            this.grpHistorique.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgParties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCriteres;
        private System.Windows.Forms.GroupBox grpRSelect;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.ComboBox cboAbonnement;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Label lblAbonnementTrouve;
        private System.Windows.Forms.Label lblRechercher;
        private System.Windows.Forms.GroupBox grpSommaire;
        private System.Windows.Forms.Label lblDateAbonnement;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblIdAbonne;
        private System.Windows.Forms.GroupBox grpHistorique;
        private System.Windows.Forms.TextBox txtDernierReabonnement;
        private System.Windows.Forms.TextBox txtDateAbonnement;
        private System.Windows.Forms.TextBox txtTypeAbonnement;
        private System.Windows.Forms.TextBox txtNomComplet;
        private System.Windows.Forms.TextBox txtIdAbonnement;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.DataGridView dgParties;
        private System.Windows.Forms.Label lblTotalParties;
        private System.Windows.Forms.Label lblTotalTrous;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtStatut;
    }
}