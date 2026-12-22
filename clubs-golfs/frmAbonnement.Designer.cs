namespace clubs_golfs
{
    partial class frmAbonnement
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblAbonnement = new System.Windows.Forms.Label();
            this.btnQuitterAbonnement = new System.Windows.Forms.Button();
            this.cboTypeAbonnement = new System.Windows.Forms.ComboBox();
            this.cboAbonnement = new System.Windows.Forms.Label();
            this.grpEntete = new System.Windows.Forms.GroupBox();
            this.lblDateAbonnement = new System.Windows.Forms.Label();
            this.lblIdAbonnement = new System.Windows.Forms.Label();
            this.txtIdAbonnement = new System.Windows.Forms.TextBox();
            this.dtpAbonnement = new System.Windows.Forms.DateTimePicker();
            this.grpAbonnePrincipal = new System.Windows.Forms.GroupBox();
            this.nupNoCiviqueAP = new System.Windows.Forms.NumericUpDown();
            this.mtxtCellulaire = new System.Windows.Forms.MaskedTextBox();
            this.mtxtTelephone = new System.Windows.Forms.MaskedTextBox();
            this.mtxtCodePostal = new System.Windows.Forms.MaskedTextBox();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.checkRemarque = new System.Windows.Forms.CheckBox();
            this.lblNoCivique = new System.Windows.Forms.Label();
            this.cboProvince = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCourriel = new System.Windows.Forms.TextBox();
            this.lblCellulaire = new System.Windows.Forms.Label();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.lblCodePostal = new System.Windows.Forms.Label();
            this.lblProvince = new System.Windows.Forms.Label();
            this.lblVille = new System.Windows.Forms.Label();
            this.txtVilleAP = new System.Windows.Forms.TextBox();
            this.lblRue = new System.Windows.Forms.Label();
            this.txtRueAP = new System.Windows.Forms.TextBox();
            this.dtpNaissanceAP = new System.Windows.Forms.DateTimePicker();
            this.lblDateNaissanceAP = new System.Windows.Forms.Label();
            this.cboSexeAP = new System.Windows.Forms.ComboBox();
            this.lblSexe = new System.Windows.Forms.Label();
            this.lblNomAP = new System.Windows.Forms.Label();
            this.lblPrenomAP = new System.Windows.Forms.Label();
            this.txtNomAP = new System.Windows.Forms.TextBox();
            this.txtPrenomAP = new System.Windows.Forms.TextBox();
            this.grpConjoint = new System.Windows.Forms.GroupBox();
            this.lblIdCJ = new System.Windows.Forms.Label();
            this.cboSexeCJ = new System.Windows.Forms.ComboBox();
            this.txtApercuIdConjoint = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRqCJ = new System.Windows.Forms.TextBox();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.lblDateNaissanceCJ = new System.Windows.Forms.Label();
            this.dtpNaissanceCJ = new System.Windows.Forms.DateTimePicker();
            this.lblNomCJ = new System.Windows.Forms.Label();
            this.txtNomCJ = new System.Windows.Forms.TextBox();
            this.lblPrenomCJ = new System.Windows.Forms.Label();
            this.txtPrenomCJ = new System.Windows.Forms.TextBox();
            this.grpEnfants = new System.Windows.Forms.GroupBox();
            this.dgEnfants = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrenom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSexe = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colDateNaissance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarque = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nudNbEnfants = new System.Windows.Forms.NumericUpDown();
            this.lblEnfants = new System.Windows.Forms.Label();
            this.errAbonnement = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnEnregistrerAbonnement = new System.Windows.Forms.Button();
            this.btnAnnulerAbonnement = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.grpEntete.SuspendLayout();
            this.grpAbonnePrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupNoCiviqueAP)).BeginInit();
            this.grpConjoint.SuspendLayout();
            this.grpEnfants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEnfants)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNbEnfants)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errAbonnement)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(140)))), ((int)(((byte)(50)))));
            this.panel1.Controls.Add(this.lblAbonnement);
            this.panel1.Controls.Add(this.btnQuitterAbonnement);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1251, 42);
            this.panel1.TabIndex = 10;
            // 
            // lblAbonnement
            // 
            this.lblAbonnement.AutoSize = true;
            this.lblAbonnement.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAbonnement.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblAbonnement.Location = new System.Drawing.Point(17, 6);
            this.lblAbonnement.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAbonnement.Name = "lblAbonnement";
            this.lblAbonnement.Size = new System.Drawing.Size(114, 23);
            this.lblAbonnement.TabIndex = 21;
            this.lblAbonnement.Text = "Abonnement";
            // 
            // btnQuitterAbonnement
            // 
            this.btnQuitterAbonnement.BackColor = System.Drawing.Color.Red;
            this.btnQuitterAbonnement.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnQuitterAbonnement.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitterAbonnement.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnQuitterAbonnement.Location = new System.Drawing.Point(1208, 0);
            this.btnQuitterAbonnement.Margin = new System.Windows.Forms.Padding(2);
            this.btnQuitterAbonnement.Name = "btnQuitterAbonnement";
            this.btnQuitterAbonnement.Size = new System.Drawing.Size(43, 42);
            this.btnQuitterAbonnement.TabIndex = 10;
            this.btnQuitterAbonnement.TabStop = false;
            this.btnQuitterAbonnement.Text = "🗙";
            this.btnQuitterAbonnement.UseVisualStyleBackColor = false;
            this.btnQuitterAbonnement.Click += new System.EventHandler(this.btnQuitterAbonnement_Click);
            // 
            // cboTypeAbonnement
            // 
            this.cboTypeAbonnement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTypeAbonnement.FormattingEnabled = true;
            this.cboTypeAbonnement.Location = new System.Drawing.Point(18, 37);
            this.cboTypeAbonnement.Name = "cboTypeAbonnement";
            this.cboTypeAbonnement.Size = new System.Drawing.Size(289, 24);
            this.cboTypeAbonnement.TabIndex = 0;
            this.cboTypeAbonnement.SelectedIndexChanged += new System.EventHandler(this.cboTypeAbonnement_SelectedIndexChanged);
            // 
            // cboAbonnement
            // 
            this.cboAbonnement.AutoSize = true;
            this.cboAbonnement.Location = new System.Drawing.Point(15, 18);
            this.cboAbonnement.Name = "cboAbonnement";
            this.cboAbonnement.Size = new System.Drawing.Size(128, 16);
            this.cboAbonnement.TabIndex = 13;
            this.cboAbonnement.Text = "Type d\'abonnement";
            // 
            // grpEntete
            // 
            this.grpEntete.Controls.Add(this.lblDateAbonnement);
            this.grpEntete.Controls.Add(this.lblIdAbonnement);
            this.grpEntete.Controls.Add(this.txtIdAbonnement);
            this.grpEntete.Controls.Add(this.dtpAbonnement);
            this.grpEntete.Controls.Add(this.cboAbonnement);
            this.grpEntete.Controls.Add(this.cboTypeAbonnement);
            this.grpEntete.Location = new System.Drawing.Point(12, 47);
            this.grpEntete.Name = "grpEntete";
            this.grpEntete.Size = new System.Drawing.Size(1205, 66);
            this.grpEntete.TabIndex = 14;
            this.grpEntete.TabStop = false;
            // 
            // lblDateAbonnement
            // 
            this.lblDateAbonnement.AutoSize = true;
            this.lblDateAbonnement.Location = new System.Drawing.Point(914, 18);
            this.lblDateAbonnement.Name = "lblDateAbonnement";
            this.lblDateAbonnement.Size = new System.Drawing.Size(125, 16);
            this.lblDateAbonnement.TabIndex = 17;
            this.lblDateAbonnement.Text = "Date d\'abonnement";
            // 
            // lblIdAbonnement
            // 
            this.lblIdAbonnement.AutoSize = true;
            this.lblIdAbonnement.Location = new System.Drawing.Point(533, 18);
            this.lblIdAbonnement.Name = "lblIdAbonnement";
            this.lblIdAbonnement.Size = new System.Drawing.Size(99, 16);
            this.lblIdAbonnement.TabIndex = 16;
            this.lblIdAbonnement.Text = "ID Abonnement";
            // 
            // txtIdAbonnement
            // 
            this.txtIdAbonnement.Location = new System.Drawing.Point(530, 37);
            this.txtIdAbonnement.Name = "txtIdAbonnement";
            this.txtIdAbonnement.ReadOnly = true;
            this.txtIdAbonnement.Size = new System.Drawing.Size(154, 22);
            this.txtIdAbonnement.TabIndex = 1;
            // 
            // dtpAbonnement
            // 
            this.dtpAbonnement.Enabled = false;
            this.dtpAbonnement.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAbonnement.Location = new System.Drawing.Point(917, 37);
            this.dtpAbonnement.Name = "dtpAbonnement";
            this.dtpAbonnement.Size = new System.Drawing.Size(162, 22);
            this.dtpAbonnement.TabIndex = 2;
            // 
            // grpAbonnePrincipal
            // 
            this.grpAbonnePrincipal.Controls.Add(this.nupNoCiviqueAP);
            this.grpAbonnePrincipal.Controls.Add(this.mtxtCellulaire);
            this.grpAbonnePrincipal.Controls.Add(this.mtxtTelephone);
            this.grpAbonnePrincipal.Controls.Add(this.mtxtCodePostal);
            this.grpAbonnePrincipal.Controls.Add(this.tbRemarque);
            this.grpAbonnePrincipal.Controls.Add(this.checkRemarque);
            this.grpAbonnePrincipal.Controls.Add(this.lblNoCivique);
            this.grpAbonnePrincipal.Controls.Add(this.cboProvince);
            this.grpAbonnePrincipal.Controls.Add(this.label1);
            this.grpAbonnePrincipal.Controls.Add(this.txtCourriel);
            this.grpAbonnePrincipal.Controls.Add(this.lblCellulaire);
            this.grpAbonnePrincipal.Controls.Add(this.lblTelephone);
            this.grpAbonnePrincipal.Controls.Add(this.lblCodePostal);
            this.grpAbonnePrincipal.Controls.Add(this.lblProvince);
            this.grpAbonnePrincipal.Controls.Add(this.lblVille);
            this.grpAbonnePrincipal.Controls.Add(this.txtVilleAP);
            this.grpAbonnePrincipal.Controls.Add(this.lblRue);
            this.grpAbonnePrincipal.Controls.Add(this.txtRueAP);
            this.grpAbonnePrincipal.Controls.Add(this.dtpNaissanceAP);
            this.grpAbonnePrincipal.Controls.Add(this.lblDateNaissanceAP);
            this.grpAbonnePrincipal.Controls.Add(this.cboSexeAP);
            this.grpAbonnePrincipal.Controls.Add(this.lblSexe);
            this.grpAbonnePrincipal.Controls.Add(this.lblNomAP);
            this.grpAbonnePrincipal.Controls.Add(this.lblPrenomAP);
            this.grpAbonnePrincipal.Controls.Add(this.txtNomAP);
            this.grpAbonnePrincipal.Controls.Add(this.txtPrenomAP);
            this.grpAbonnePrincipal.Location = new System.Drawing.Point(21, 129);
            this.grpAbonnePrincipal.Name = "grpAbonnePrincipal";
            this.grpAbonnePrincipal.Size = new System.Drawing.Size(532, 625);
            this.grpAbonnePrincipal.TabIndex = 15;
            this.grpAbonnePrincipal.TabStop = false;
            this.grpAbonnePrincipal.Text = "Abonné(e) principal(e)";
            // 
            // nupNoCiviqueAP
            // 
            this.nupNoCiviqueAP.Location = new System.Drawing.Point(147, 170);
            this.nupNoCiviqueAP.Maximum = new decimal(new int[] {
            30000,
            0,
            0,
            0});
            this.nupNoCiviqueAP.Name = "nupNoCiviqueAP";
            this.nupNoCiviqueAP.Size = new System.Drawing.Size(112, 22);
            this.nupNoCiviqueAP.TabIndex = 5;
            // 
            // mtxtCellulaire
            // 
            this.mtxtCellulaire.Location = new System.Drawing.Point(147, 425);
            this.mtxtCellulaire.Mask = "(999) 000-0000";
            this.mtxtCellulaire.Name = "mtxtCellulaire";
            this.mtxtCellulaire.Size = new System.Drawing.Size(216, 22);
            this.mtxtCellulaire.TabIndex = 11;
            // 
            // mtxtTelephone
            // 
            this.mtxtTelephone.Location = new System.Drawing.Point(147, 379);
            this.mtxtTelephone.Mask = "(999) 000-0000";
            this.mtxtTelephone.Name = "mtxtTelephone";
            this.mtxtTelephone.Size = new System.Drawing.Size(216, 22);
            this.mtxtTelephone.TabIndex = 10;
            // 
            // mtxtCodePostal
            // 
            this.mtxtCodePostal.Location = new System.Drawing.Point(147, 330);
            this.mtxtCodePostal.Mask = "L0L 0L0";
            this.mtxtCodePostal.Name = "mtxtCodePostal";
            this.mtxtCodePostal.Size = new System.Drawing.Size(100, 22);
            this.mtxtCodePostal.TabIndex = 9;
            // 
            // tbRemarque
            // 
            this.tbRemarque.Enabled = false;
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRemarque.Location = new System.Drawing.Point(19, 533);
            this.tbRemarque.Margin = new System.Windows.Forms.Padding(2);
            this.tbRemarque.MaxLength = 100;
            this.tbRemarque.Multiline = true;
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.ReadOnly = true;
            this.tbRemarque.Size = new System.Drawing.Size(473, 87);
            this.tbRemarque.TabIndex = 13;
            // 
            // checkRemarque
            // 
            this.checkRemarque.AutoSize = true;
            this.checkRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkRemarque.Location = new System.Drawing.Point(9, 508);
            this.checkRemarque.Margin = new System.Windows.Forms.Padding(2);
            this.checkRemarque.Name = "checkRemarque";
            this.checkRemarque.Size = new System.Drawing.Size(187, 24);
            this.checkRemarque.TabIndex = 16;
            this.checkRemarque.Text = "Ajouter une remarque ?";
            this.checkRemarque.UseVisualStyleBackColor = true;
            this.checkRemarque.CheckedChanged += new System.EventHandler(this.checkRemarque_CheckedChanged);
            // 
            // lblNoCivique
            // 
            this.lblNoCivique.AutoSize = true;
            this.lblNoCivique.Location = new System.Drawing.Point(6, 176);
            this.lblNoCivique.Name = "lblNoCivique";
            this.lblNoCivique.Size = new System.Drawing.Size(71, 16);
            this.lblNoCivique.TabIndex = 37;
            this.lblNoCivique.Text = "No civique";
            // 
            // cboProvince
            // 
            this.cboProvince.FormattingEnabled = true;
            this.cboProvince.Location = new System.Drawing.Point(147, 285);
            this.cboProvince.Name = "cboProvince";
            this.cboProvince.Size = new System.Drawing.Size(201, 24);
            this.cboProvince.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 468);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 16);
            this.label1.TabIndex = 35;
            this.label1.Text = "Courriel";
            // 
            // txtCourriel
            // 
            this.txtCourriel.Location = new System.Drawing.Point(147, 462);
            this.txtCourriel.MaxLength = 20;
            this.txtCourriel.Name = "txtCourriel";
            this.txtCourriel.Size = new System.Drawing.Size(347, 22);
            this.txtCourriel.TabIndex = 12;
            this.txtCourriel.Validating += new System.ComponentModel.CancelEventHandler(this.txtCourriel_Validating);
            // 
            // lblCellulaire
            // 
            this.lblCellulaire.AutoSize = true;
            this.lblCellulaire.Location = new System.Drawing.Point(7, 425);
            this.lblCellulaire.Name = "lblCellulaire";
            this.lblCellulaire.Size = new System.Drawing.Size(63, 16);
            this.lblCellulaire.TabIndex = 33;
            this.lblCellulaire.Text = "Cellulaire";
            // 
            // lblTelephone
            // 
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Location = new System.Drawing.Point(7, 379);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(73, 16);
            this.lblTelephone.TabIndex = 31;
            this.lblTelephone.Text = "Téléphone";
            // 
            // lblCodePostal
            // 
            this.lblCodePostal.AutoSize = true;
            this.lblCodePostal.Location = new System.Drawing.Point(6, 336);
            this.lblCodePostal.Name = "lblCodePostal";
            this.lblCodePostal.Size = new System.Drawing.Size(80, 16);
            this.lblCodePostal.TabIndex = 29;
            this.lblCodePostal.Text = "Code postal";
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Location = new System.Drawing.Point(6, 294);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(60, 16);
            this.lblProvince.TabIndex = 27;
            this.lblProvince.Text = "Province";
            // 
            // lblVille
            // 
            this.lblVille.AutoSize = true;
            this.lblVille.Location = new System.Drawing.Point(6, 254);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(33, 16);
            this.lblVille.TabIndex = 25;
            this.lblVille.Text = "Ville";
            // 
            // txtVilleAP
            // 
            this.txtVilleAP.Location = new System.Drawing.Point(147, 248);
            this.txtVilleAP.MaxLength = 20;
            this.txtVilleAP.Name = "txtVilleAP";
            this.txtVilleAP.Size = new System.Drawing.Size(347, 22);
            this.txtVilleAP.TabIndex = 7;
            this.txtVilleAP.Validating += new System.ComponentModel.CancelEventHandler(this.txtVilleAP_Validating);
            // 
            // lblRue
            // 
            this.lblRue.AutoSize = true;
            this.lblRue.Location = new System.Drawing.Point(6, 210);
            this.lblRue.Name = "lblRue";
            this.lblRue.Size = new System.Drawing.Size(32, 16);
            this.lblRue.TabIndex = 21;
            this.lblRue.Text = "Rue";
            // 
            // txtRueAP
            // 
            this.txtRueAP.Location = new System.Drawing.Point(147, 204);
            this.txtRueAP.MaxLength = 30;
            this.txtRueAP.Name = "txtRueAP";
            this.txtRueAP.Size = new System.Drawing.Size(347, 22);
            this.txtRueAP.TabIndex = 6;
            // 
            // dtpNaissanceAP
            // 
            this.dtpNaissanceAP.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNaissanceAP.Location = new System.Drawing.Point(147, 132);
            this.dtpNaissanceAP.Name = "dtpNaissanceAP";
            this.dtpNaissanceAP.Size = new System.Drawing.Size(112, 22);
            this.dtpNaissanceAP.TabIndex = 4;
            this.dtpNaissanceAP.Validating += new System.ComponentModel.CancelEventHandler(this.dtpNaissanceAP_Validating);
            // 
            // lblDateNaissanceAP
            // 
            this.lblDateNaissanceAP.AutoSize = true;
            this.lblDateNaissanceAP.Location = new System.Drawing.Point(6, 137);
            this.lblDateNaissanceAP.Name = "lblDateNaissanceAP";
            this.lblDateNaissanceAP.Size = new System.Drawing.Size(120, 16);
            this.lblDateNaissanceAP.TabIndex = 22;
            this.lblDateNaissanceAP.Text = "Date de naissance";
            // 
            // cboSexeAP
            // 
            this.cboSexeAP.FormattingEnabled = true;
            this.cboSexeAP.ItemHeight = 16;
            this.cboSexeAP.Location = new System.Drawing.Point(147, 92);
            this.cboSexeAP.Name = "cboSexeAP";
            this.cboSexeAP.Size = new System.Drawing.Size(112, 24);
            this.cboSexeAP.TabIndex = 3;
            // 
            // lblSexe
            // 
            this.lblSexe.AutoSize = true;
            this.lblSexe.Location = new System.Drawing.Point(6, 100);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(38, 16);
            this.lblSexe.TabIndex = 20;
            this.lblSexe.Text = "Sexe";
            // 
            // lblNomAP
            // 
            this.lblNomAP.AutoSize = true;
            this.lblNomAP.Location = new System.Drawing.Point(6, 37);
            this.lblNomAP.Name = "lblNomAP";
            this.lblNomAP.Size = new System.Drawing.Size(36, 16);
            this.lblNomAP.TabIndex = 17;
            this.lblNomAP.Text = "Nom";
            // 
            // lblPrenomAP
            // 
            this.lblPrenomAP.AutoSize = true;
            this.lblPrenomAP.Location = new System.Drawing.Point(279, 37);
            this.lblPrenomAP.Name = "lblPrenomAP";
            this.lblPrenomAP.Size = new System.Drawing.Size(69, 16);
            this.lblPrenomAP.TabIndex = 19;
            this.lblPrenomAP.Text = "Prénom(s)";
            // 
            // txtNomAP
            // 
            this.txtNomAP.Location = new System.Drawing.Point(9, 56);
            this.txtNomAP.MaxLength = 50;
            this.txtNomAP.Name = "txtNomAP";
            this.txtNomAP.Size = new System.Drawing.Size(250, 22);
            this.txtNomAP.TabIndex = 1;
            this.txtNomAP.Validating += new System.ComponentModel.CancelEventHandler(this.txtNomAP_Validating);
            // 
            // txtPrenomAP
            // 
            this.txtPrenomAP.Location = new System.Drawing.Point(282, 56);
            this.txtPrenomAP.MaxLength = 50;
            this.txtPrenomAP.Name = "txtPrenomAP";
            this.txtPrenomAP.Size = new System.Drawing.Size(212, 22);
            this.txtPrenomAP.TabIndex = 2;
            this.txtPrenomAP.Validating += new System.ComponentModel.CancelEventHandler(this.txtPrenomAP_Validating);
            // 
            // grpConjoint
            // 
            this.grpConjoint.Controls.Add(this.lblIdCJ);
            this.grpConjoint.Controls.Add(this.cboSexeCJ);
            this.grpConjoint.Controls.Add(this.txtApercuIdConjoint);
            this.grpConjoint.Controls.Add(this.label2);
            this.grpConjoint.Controls.Add(this.txtRqCJ);
            this.grpConjoint.Controls.Add(this.lblRemarque);
            this.grpConjoint.Controls.Add(this.lblDateNaissanceCJ);
            this.grpConjoint.Controls.Add(this.dtpNaissanceCJ);
            this.grpConjoint.Controls.Add(this.lblNomCJ);
            this.grpConjoint.Controls.Add(this.txtNomCJ);
            this.grpConjoint.Controls.Add(this.lblPrenomCJ);
            this.grpConjoint.Controls.Add(this.txtPrenomCJ);
            this.grpConjoint.Enabled = false;
            this.grpConjoint.Location = new System.Drawing.Point(567, 129);
            this.grpConjoint.Name = "grpConjoint";
            this.grpConjoint.Size = new System.Drawing.Size(650, 242);
            this.grpConjoint.TabIndex = 16;
            this.grpConjoint.TabStop = false;
            this.grpConjoint.Text = "Conjoint(e)";
            // 
            // lblIdCJ
            // 
            this.lblIdCJ.AutoSize = true;
            this.lblIdCJ.Location = new System.Drawing.Point(7, 18);
            this.lblIdCJ.Name = "lblIdCJ";
            this.lblIdCJ.Size = new System.Drawing.Size(152, 16);
            this.lblIdCJ.TabIndex = 19;
            this.lblIdCJ.Text = "ID Conjoint(e) abonné(e)";
            // 
            // cboSexeCJ
            // 
            this.cboSexeCJ.FormattingEnabled = true;
            this.cboSexeCJ.Location = new System.Drawing.Point(362, 131);
            this.cboSexeCJ.Name = "cboSexeCJ";
            this.cboSexeCJ.Size = new System.Drawing.Size(123, 24);
            this.cboSexeCJ.TabIndex = 19;
            // 
            // txtApercuIdConjoint
            // 
            this.txtApercuIdConjoint.Location = new System.Drawing.Point(5, 37);
            this.txtApercuIdConjoint.Name = "txtApercuIdConjoint";
            this.txtApercuIdConjoint.ReadOnly = true;
            this.txtApercuIdConjoint.Size = new System.Drawing.Size(212, 22);
            this.txtApercuIdConjoint.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(318, 137);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 16);
            this.label2.TabIndex = 46;
            this.label2.Text = "Sexe";
            // 
            // txtRqCJ
            // 
            this.txtRqCJ.Location = new System.Drawing.Point(147, 176);
            this.txtRqCJ.MaxLength = 100;
            this.txtRqCJ.Multiline = true;
            this.txtRqCJ.Name = "txtRqCJ";
            this.txtRqCJ.Size = new System.Drawing.Size(449, 54);
            this.txtRqCJ.TabIndex = 20;
            // 
            // lblRemarque
            // 
            this.lblRemarque.AutoSize = true;
            this.lblRemarque.Location = new System.Drawing.Point(6, 182);
            this.lblRemarque.Name = "lblRemarque";
            this.lblRemarque.Size = new System.Drawing.Size(71, 16);
            this.lblRemarque.TabIndex = 41;
            this.lblRemarque.Text = "Remarque";
            // 
            // lblDateNaissanceCJ
            // 
            this.lblDateNaissanceCJ.AutoSize = true;
            this.lblDateNaissanceCJ.Location = new System.Drawing.Point(6, 137);
            this.lblDateNaissanceCJ.Name = "lblDateNaissanceCJ";
            this.lblDateNaissanceCJ.Size = new System.Drawing.Size(120, 16);
            this.lblDateNaissanceCJ.TabIndex = 40;
            this.lblDateNaissanceCJ.Text = "Date de naissance";
            // 
            // dtpNaissanceCJ
            // 
            this.dtpNaissanceCJ.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNaissanceCJ.Location = new System.Drawing.Point(147, 132);
            this.dtpNaissanceCJ.Name = "dtpNaissanceCJ";
            this.dtpNaissanceCJ.Size = new System.Drawing.Size(112, 22);
            this.dtpNaissanceCJ.TabIndex = 18;
            // 
            // lblNomCJ
            // 
            this.lblNomCJ.AutoSize = true;
            this.lblNomCJ.Location = new System.Drawing.Point(2, 71);
            this.lblNomCJ.Name = "lblNomCJ";
            this.lblNomCJ.Size = new System.Drawing.Size(36, 16);
            this.lblNomCJ.TabIndex = 23;
            this.lblNomCJ.Text = "Nom";
            // 
            // txtNomCJ
            // 
            this.txtNomCJ.Location = new System.Drawing.Point(5, 90);
            this.txtNomCJ.MaxLength = 50;
            this.txtNomCJ.Name = "txtNomCJ";
            this.txtNomCJ.Size = new System.Drawing.Size(254, 22);
            this.txtNomCJ.TabIndex = 16;
            this.txtNomCJ.Validating += new System.ComponentModel.CancelEventHandler(this.txtNomCJ_Validating);
            // 
            // lblPrenomCJ
            // 
            this.lblPrenomCJ.AutoSize = true;
            this.lblPrenomCJ.Location = new System.Drawing.Point(318, 71);
            this.lblPrenomCJ.Name = "lblPrenomCJ";
            this.lblPrenomCJ.Size = new System.Drawing.Size(69, 16);
            this.lblPrenomCJ.TabIndex = 25;
            this.lblPrenomCJ.Text = "Prénom(s)";
            // 
            // txtPrenomCJ
            // 
            this.txtPrenomCJ.Location = new System.Drawing.Point(321, 90);
            this.txtPrenomCJ.MaxLength = 50;
            this.txtPrenomCJ.Name = "txtPrenomCJ";
            this.txtPrenomCJ.Size = new System.Drawing.Size(271, 22);
            this.txtPrenomCJ.TabIndex = 17;
            // 
            // grpEnfants
            // 
            this.grpEnfants.Controls.Add(this.dgEnfants);
            this.grpEnfants.Controls.Add(this.nudNbEnfants);
            this.grpEnfants.Controls.Add(this.lblEnfants);
            this.grpEnfants.Location = new System.Drawing.Point(567, 377);
            this.grpEnfants.Name = "grpEnfants";
            this.grpEnfants.Size = new System.Drawing.Size(650, 236);
            this.grpEnfants.TabIndex = 43;
            this.grpEnfants.TabStop = false;
            this.grpEnfants.Text = "Enfant(s)";
            // 
            // dgEnfants
            // 
            this.dgEnfants.AllowUserToAddRows = false;
            this.dgEnfants.AllowUserToDeleteRows = false;
            this.dgEnfants.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgEnfants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgEnfants.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colNom,
            this.colPrenom,
            this.colSexe,
            this.colDateNaissance,
            this.colRemarque});
            this.dgEnfants.Location = new System.Drawing.Point(19, 63);
            this.dgEnfants.Name = "dgEnfants";
            this.dgEnfants.RowHeadersVisible = false;
            this.dgEnfants.RowHeadersWidth = 51;
            this.dgEnfants.RowTemplate.Height = 24;
            this.dgEnfants.Size = new System.Drawing.Size(601, 137);
            this.dgEnfants.TabIndex = 45;
            // 
            // colId
            // 
            this.colId.FillWeight = 95F;
            this.colId.HeaderText = "ID";
            this.colId.MinimumWidth = 6;
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            // 
            // colNom
            // 
            this.colNom.FillWeight = 110F;
            this.colNom.HeaderText = "Nom";
            this.colNom.MaxInputLength = 50;
            this.colNom.MinimumWidth = 6;
            this.colNom.Name = "colNom";
            // 
            // colPrenom
            // 
            this.colPrenom.FillWeight = 110F;
            this.colPrenom.HeaderText = "Prénom";
            this.colPrenom.MaxInputLength = 50;
            this.colPrenom.MinimumWidth = 6;
            this.colPrenom.Name = "colPrenom";
            // 
            // colSexe
            // 
            this.colSexe.HeaderText = "Sexe";
            this.colSexe.Items.AddRange(new object[] {
            "H",
            "F"});
            this.colSexe.MinimumWidth = 6;
            this.colSexe.Name = "colSexe";
            // 
            // colDateNaissance
            // 
            this.colDateNaissance.FillWeight = 120F;
            this.colDateNaissance.HeaderText = "Naissance";
            this.colDateNaissance.MaxInputLength = 10;
            this.colDateNaissance.MinimumWidth = 6;
            this.colDateNaissance.Name = "colDateNaissance";
            // 
            // colRemarque
            // 
            this.colRemarque.FillWeight = 120F;
            this.colRemarque.HeaderText = "Remarque";
            this.colRemarque.MaxInputLength = 100;
            this.colRemarque.MinimumWidth = 6;
            this.colRemarque.Name = "colRemarque";
            // 
            // nudNbEnfants
            // 
            this.nudNbEnfants.Location = new System.Drawing.Point(168, 35);
            this.nudNbEnfants.Name = "nudNbEnfants";
            this.nudNbEnfants.Size = new System.Drawing.Size(61, 22);
            this.nudNbEnfants.TabIndex = 21;
            this.nudNbEnfants.ValueChanged += new System.EventHandler(this.nudNbEnfants_ValueChanged);
            // 
            // lblEnfants
            // 
            this.lblEnfants.AutoSize = true;
            this.lblEnfants.Location = new System.Drawing.Point(16, 37);
            this.lblEnfants.Name = "lblEnfants";
            this.lblEnfants.Size = new System.Drawing.Size(128, 16);
            this.lblEnfants.TabIndex = 43;
            this.lblEnfants.Text = "Nombre d\'enfants(s)";
            // 
            // errAbonnement
            // 
            this.errAbonnement.ContainerControl = this;
            // 
            // btnEnregistrerAbonnement
            // 
            this.btnEnregistrerAbonnement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(77)))), ((int)(((byte)(35)))));
            this.btnEnregistrerAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnregistrerAbonnement.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEnregistrerAbonnement.Location = new System.Drawing.Point(576, 637);
            this.btnEnregistrerAbonnement.Margin = new System.Windows.Forms.Padding(2);
            this.btnEnregistrerAbonnement.Name = "btnEnregistrerAbonnement";
            this.btnEnregistrerAbonnement.Size = new System.Drawing.Size(208, 38);
            this.btnEnregistrerAbonnement.TabIndex = 22;
            this.btnEnregistrerAbonnement.Text = "Inscrire cet abonnement";
            this.btnEnregistrerAbonnement.UseVisualStyleBackColor = false;
            this.btnEnregistrerAbonnement.Click += new System.EventHandler(this.btnEnregistrerAbonnement_Click);
            // 
            // btnAnnulerAbonnement
            // 
            this.btnAnnulerAbonnement.BackColor = System.Drawing.Color.Red;
            this.btnAnnulerAbonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnulerAbonnement.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAnnulerAbonnement.Location = new System.Drawing.Point(801, 637);
            this.btnAnnulerAbonnement.Margin = new System.Windows.Forms.Padding(2);
            this.btnAnnulerAbonnement.Name = "btnAnnulerAbonnement";
            this.btnAnnulerAbonnement.Size = new System.Drawing.Size(208, 38);
            this.btnAnnulerAbonnement.TabIndex = 23;
            this.btnAnnulerAbonnement.Text = "Annuler";
            this.btnAnnulerAbonnement.UseVisualStyleBackColor = false;
            // 
            // frmAbonnement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1251, 766);
            this.Controls.Add(this.btnAnnulerAbonnement);
            this.Controls.Add(this.btnEnregistrerAbonnement);
            this.Controls.Add(this.grpEnfants);
            this.Controls.Add(this.grpConjoint);
            this.Controls.Add(this.grpAbonnePrincipal);
            this.Controls.Add(this.grpEntete);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmAbonnement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAbonnement_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.grpEntete.ResumeLayout(false);
            this.grpEntete.PerformLayout();
            this.grpAbonnePrincipal.ResumeLayout(false);
            this.grpAbonnePrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupNoCiviqueAP)).EndInit();
            this.grpConjoint.ResumeLayout(false);
            this.grpConjoint.PerformLayout();
            this.grpEnfants.ResumeLayout(false);
            this.grpEnfants.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEnfants)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNbEnfants)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errAbonnement)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblAbonnement;
        private System.Windows.Forms.Button btnQuitterAbonnement;
        private System.Windows.Forms.ComboBox cboTypeAbonnement;
        private System.Windows.Forms.Label cboAbonnement;
        private System.Windows.Forms.GroupBox grpEntete;
        private System.Windows.Forms.TextBox txtIdAbonnement;
        private System.Windows.Forms.Label lblIdAbonnement;
        private System.Windows.Forms.DateTimePicker dtpAbonnement;
        private System.Windows.Forms.Label lblDateAbonnement;
        private System.Windows.Forms.GroupBox grpAbonnePrincipal;
        private System.Windows.Forms.Label lblRue;
        private System.Windows.Forms.TextBox txtRueAP;
        private System.Windows.Forms.Label lblNomAP;
        private System.Windows.Forms.TextBox txtNomAP;
        private System.Windows.Forms.Label lblPrenomAP;
        private System.Windows.Forms.TextBox txtPrenomAP;
        private System.Windows.Forms.Label lblSexe;
        private System.Windows.Forms.DateTimePicker dtpNaissanceAP;
        private System.Windows.Forms.Label lblDateNaissanceAP;
        private System.Windows.Forms.ComboBox cboSexeAP;
        private System.Windows.Forms.Label lblCellulaire;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.Label lblCodePostal;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.Label lblVille;
        private System.Windows.Forms.TextBox txtVilleAP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCourriel;
        private System.Windows.Forms.Label lblNoCivique;
        private System.Windows.Forms.ComboBox cboProvince;
        private System.Windows.Forms.CheckBox checkRemarque;
        private System.Windows.Forms.TextBox tbRemarque;
        private System.Windows.Forms.GroupBox grpConjoint;
        private System.Windows.Forms.Label lblNomCJ;
        private System.Windows.Forms.TextBox txtNomCJ;
        private System.Windows.Forms.Label lblPrenomCJ;
        private System.Windows.Forms.TextBox txtPrenomCJ;
        private System.Windows.Forms.DateTimePicker dtpNaissanceCJ;
        private System.Windows.Forms.Label lblDateNaissanceCJ;
        private System.Windows.Forms.TextBox txtRqCJ;
        private System.Windows.Forms.Label lblRemarque;
        private System.Windows.Forms.GroupBox grpEnfants;
        private System.Windows.Forms.Label lblEnfants;
        private System.Windows.Forms.MaskedTextBox mtxtCodePostal;
        private System.Windows.Forms.MaskedTextBox mtxtCellulaire;
        private System.Windows.Forms.MaskedTextBox mtxtTelephone;
        private System.Windows.Forms.ErrorProvider errAbonnement;
        private System.Windows.Forms.Button btnAnnulerAbonnement;
        private System.Windows.Forms.Button btnEnregistrerAbonnement;
        private System.Windows.Forms.DataGridView dgEnfants;
        private System.Windows.Forms.NumericUpDown nudNbEnfants;
        private System.Windows.Forms.ComboBox cboSexeCJ;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblIdCJ;
        private System.Windows.Forms.TextBox txtApercuIdConjoint;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrenom;
        private System.Windows.Forms.DataGridViewComboBoxColumn colSexe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDateNaissance;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarque;
        private System.Windows.Forms.NumericUpDown nupNoCiviqueAP;
    }
}