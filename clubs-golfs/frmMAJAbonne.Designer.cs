namespace clubs_golfs
{
    partial class frmMAJAbonne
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMAJAbonne));
            this.grpRSelect = new System.Windows.Forms.GroupBox();
            this.btnRechercher = new System.Windows.Forms.Button();
            this.cboAbonnement = new System.Windows.Forms.ComboBox();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.lblAbonnementTrouve = new System.Windows.Forms.Label();
            this.lblRechercher = new System.Windows.Forms.Label();
            this.grpInfos = new System.Windows.Forms.GroupBox();
            this.cboTypeAbonnement = new System.Windows.Forms.ComboBox();
            this.btnModifier = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.nupNoCiviqueAP = new System.Windows.Forms.NumericUpDown();
            this.mtxtCellulaire = new System.Windows.Forms.MaskedTextBox();
            this.mtxtTelephone = new System.Windows.Forms.MaskedTextBox();
            this.lblDateNaissanceAP = new System.Windows.Forms.Label();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.mtxtCodePostal = new System.Windows.Forms.MaskedTextBox();
            this.txtRueAP = new System.Windows.Forms.TextBox();
            this.lblCodePostal = new System.Windows.Forms.Label();
            this.lblProvince = new System.Windows.Forms.Label();
            this.txtVilleAP = new System.Windows.Forms.TextBox();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.cboProvinceAP = new System.Windows.Forms.ComboBox();
            this.lblVille = new System.Windows.Forms.Label();
            this.lblRue = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.txtDateAbonnement = new System.Windows.Forms.TextBox();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.dtpNaissanceAP = new System.Windows.Forms.DateTimePicker();
            this.txtIdAbonnement = new System.Windows.Forms.TextBox();
            this.lblNoCivique = new System.Windows.Forms.Label();
            this.lblDateAbonnement = new System.Windows.Forms.Label();
            this.lblTypeAbonnement = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.txtCourriel = new System.Windows.Forms.TextBox();
            this.lblCellulaire = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.lblIdAbonement = new System.Windows.Forms.Label();
            this.lblSexe = new System.Windows.Forms.Label();
            this.cboSexeAP = new System.Windows.Forms.ComboBox();
            this.errMAJAbonne = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpEnfants = new System.Windows.Forms.GroupBox();
            this.dgEnfants = new System.Windows.Forms.DataGridView();
            this.nudNbEnfants = new System.Windows.Forms.NumericUpDown();
            this.lblEnfants = new System.Windows.Forms.Label();
            this.grpConjoint = new System.Windows.Forms.GroupBox();
            this.lblIdCJ = new System.Windows.Forms.Label();
            this.cboSexeCJ = new System.Windows.Forms.ComboBox();
            this.txtdConjoint = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRqCJ = new System.Windows.Forms.TextBox();
            this.lblRemarque = new System.Windows.Forms.Label();
            this.lblDateNaissanceCJ = new System.Windows.Forms.Label();
            this.dtpNaissanceCJ = new System.Windows.Forms.DateTimePicker();
            this.lblNomCJ = new System.Windows.Forms.Label();
            this.txtNomCJ = new System.Windows.Forms.TextBox();
            this.lblPrenomCJ = new System.Windows.Forms.Label();
            this.txtPrenomCJ = new System.Windows.Forms.TextBox();
            this.grpRSelect.SuspendLayout();
            this.grpInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupNoCiviqueAP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errMAJAbonne)).BeginInit();
            this.grpEnfants.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEnfants)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNbEnfants)).BeginInit();
            this.grpConjoint.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpRSelect
            // 
            this.grpRSelect.Controls.Add(this.btnRechercher);
            this.grpRSelect.Controls.Add(this.cboAbonnement);
            this.grpRSelect.Controls.Add(this.txtRecherche);
            this.grpRSelect.Controls.Add(this.lblAbonnementTrouve);
            this.grpRSelect.Controls.Add(this.lblRechercher);
            this.grpRSelect.Location = new System.Drawing.Point(13, 25);
            this.grpRSelect.Name = "grpRSelect";
            this.grpRSelect.Size = new System.Drawing.Size(720, 106);
            this.grpRSelect.TabIndex = 2;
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
            this.btnRechercher.TabIndex = 1;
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
            this.cboAbonnement.TabIndex = 2;
            this.cboAbonnement.SelectedIndexChanged += new System.EventHandler(this.cboAbonnement_SelectedIndexChanged);
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(207, 27);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(211, 22);
            this.txtRecherche.TabIndex = 0;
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
            // grpInfos
            // 
            this.grpInfos.Controls.Add(this.cboTypeAbonnement);
            this.grpInfos.Controls.Add(this.btnModifier);
            this.grpInfos.Controls.Add(this.label2);
            this.grpInfos.Controls.Add(this.btnSupprimer);
            this.grpInfos.Controls.Add(this.nupNoCiviqueAP);
            this.grpInfos.Controls.Add(this.mtxtCellulaire);
            this.grpInfos.Controls.Add(this.mtxtTelephone);
            this.grpInfos.Controls.Add(this.lblDateNaissanceAP);
            this.grpInfos.Controls.Add(this.lblTelephone);
            this.grpInfos.Controls.Add(this.mtxtCodePostal);
            this.grpInfos.Controls.Add(this.txtRueAP);
            this.grpInfos.Controls.Add(this.lblCodePostal);
            this.grpInfos.Controls.Add(this.lblProvince);
            this.grpInfos.Controls.Add(this.txtVilleAP);
            this.grpInfos.Controls.Add(this.txtPrenom);
            this.grpInfos.Controls.Add(this.cboProvinceAP);
            this.grpInfos.Controls.Add(this.lblVille);
            this.grpInfos.Controls.Add(this.lblRue);
            this.grpInfos.Controls.Add(this.txtNom);
            this.grpInfos.Controls.Add(this.txtDateAbonnement);
            this.grpInfos.Controls.Add(this.tbRemarque);
            this.grpInfos.Controls.Add(this.dtpNaissanceAP);
            this.grpInfos.Controls.Add(this.txtIdAbonnement);
            this.grpInfos.Controls.Add(this.lblNoCivique);
            this.grpInfos.Controls.Add(this.lblDateAbonnement);
            this.grpInfos.Controls.Add(this.lblTypeAbonnement);
            this.grpInfos.Controls.Add(this.label1);
            this.grpInfos.Controls.Add(this.lblPrenom);
            this.grpInfos.Controls.Add(this.txtCourriel);
            this.grpInfos.Controls.Add(this.lblCellulaire);
            this.grpInfos.Controls.Add(this.lblNom);
            this.grpInfos.Controls.Add(this.lblIdAbonement);
            this.grpInfos.Controls.Add(this.lblSexe);
            this.grpInfos.Controls.Add(this.cboSexeAP);
            this.grpInfos.Location = new System.Drawing.Point(13, 148);
            this.grpInfos.Name = "grpInfos";
            this.grpInfos.Size = new System.Drawing.Size(607, 632);
            this.grpInfos.TabIndex = 3;
            this.grpInfos.TabStop = false;
            this.grpInfos.Text = "Informations de l\'abonné principal";
            // 
            // cboTypeAbonnement
            // 
            this.cboTypeAbonnement.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTypeAbonnement.Enabled = false;
            this.cboTypeAbonnement.FormattingEnabled = true;
            this.cboTypeAbonnement.ItemHeight = 16;
            this.cboTypeAbonnement.Location = new System.Drawing.Point(191, 104);
            this.cboTypeAbonnement.Name = "cboTypeAbonnement";
            this.cboTypeAbonnement.Size = new System.Drawing.Size(374, 24);
            this.cboTypeAbonnement.TabIndex = 70;
            this.cboTypeAbonnement.SelectedIndexChanged += new System.EventHandler(this.cboTypeAbonnement_SelectedIndexChanged);
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnModifier.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifier.ForeColor = System.Drawing.Color.Black;
            this.btnModifier.Location = new System.Drawing.Point(347, 584);
            this.btnModifier.Margin = new System.Windows.Forms.Padding(2);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(96, 32);
            this.btnModifier.TabIndex = 24;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 521);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 16);
            this.label2.TabIndex = 69;
            this.label2.Text = "Remarque :";
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(176)))), ((int)(((byte)(42)))), ((int)(((byte)(55)))));
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupprimer.ForeColor = System.Drawing.Color.Black;
            this.btnSupprimer.Location = new System.Drawing.Point(457, 584);
            this.btnSupprimer.Margin = new System.Windows.Forms.Padding(2);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(108, 32);
            this.btnSupprimer.TabIndex = 25;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // nupNoCiviqueAP
            // 
            this.nupNoCiviqueAP.Enabled = false;
            this.nupNoCiviqueAP.Location = new System.Drawing.Point(191, 234);
            this.nupNoCiviqueAP.Maximum = new decimal(new int[] {
            30000,
            0,
            0,
            0});
            this.nupNoCiviqueAP.Name = "nupNoCiviqueAP";
            this.nupNoCiviqueAP.ReadOnly = true;
            this.nupNoCiviqueAP.Size = new System.Drawing.Size(112, 22);
            this.nupNoCiviqueAP.TabIndex = 9;
            // 
            // mtxtCellulaire
            // 
            this.mtxtCellulaire.Location = new System.Drawing.Point(459, 390);
            this.mtxtCellulaire.Mask = "(999) 000-0000";
            this.mtxtCellulaire.Name = "mtxtCellulaire";
            this.mtxtCellulaire.ReadOnly = true;
            this.mtxtCellulaire.Size = new System.Drawing.Size(106, 22);
            this.mtxtCellulaire.TabIndex = 15;
            // 
            // mtxtTelephone
            // 
            this.mtxtTelephone.Location = new System.Drawing.Point(191, 390);
            this.mtxtTelephone.Mask = "(999) 000-0000";
            this.mtxtTelephone.Name = "mtxtTelephone";
            this.mtxtTelephone.ReadOnly = true;
            this.mtxtTelephone.Size = new System.Drawing.Size(109, 22);
            this.mtxtTelephone.TabIndex = 14;
            // 
            // lblDateNaissanceAP
            // 
            this.lblDateNaissanceAP.AutoSize = true;
            this.lblDateNaissanceAP.Location = new System.Drawing.Point(323, 197);
            this.lblDateNaissanceAP.Name = "lblDateNaissanceAP";
            this.lblDateNaissanceAP.Size = new System.Drawing.Size(120, 16);
            this.lblDateNaissanceAP.TabIndex = 52;
            this.lblDateNaissanceAP.Text = "Date de naissance";
            // 
            // lblTelephone
            // 
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Location = new System.Drawing.Point(26, 396);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(79, 16);
            this.lblTelephone.TabIndex = 58;
            this.lblTelephone.Text = "Téléphone :";
            // 
            // mtxtCodePostal
            // 
            this.mtxtCodePostal.Location = new System.Drawing.Point(500, 347);
            this.mtxtCodePostal.Mask = "L0L 0L0";
            this.mtxtCodePostal.Name = "mtxtCodePostal";
            this.mtxtCodePostal.ReadOnly = true;
            this.mtxtCodePostal.Size = new System.Drawing.Size(65, 22);
            this.mtxtCodePostal.TabIndex = 13;
            // 
            // txtRueAP
            // 
            this.txtRueAP.Location = new System.Drawing.Point(191, 271);
            this.txtRueAP.MaxLength = 30;
            this.txtRueAP.Name = "txtRueAP";
            this.txtRueAP.ReadOnly = true;
            this.txtRueAP.Size = new System.Drawing.Size(374, 22);
            this.txtRueAP.TabIndex = 10;
            // 
            // lblCodePostal
            // 
            this.lblCodePostal.AutoSize = true;
            this.lblCodePostal.Location = new System.Drawing.Point(387, 350);
            this.lblCodePostal.Name = "lblCodePostal";
            this.lblCodePostal.Size = new System.Drawing.Size(86, 16);
            this.lblCodePostal.TabIndex = 57;
            this.lblCodePostal.Text = "Code postal :";
            // 
            // lblProvince
            // 
            this.lblProvince.AutoSize = true;
            this.lblProvince.Location = new System.Drawing.Point(26, 355);
            this.lblProvince.Name = "lblProvince";
            this.lblProvince.Size = new System.Drawing.Size(66, 16);
            this.lblProvince.TabIndex = 56;
            this.lblProvince.Text = "Province :";
            // 
            // txtVilleAP
            // 
            this.txtVilleAP.Location = new System.Drawing.Point(191, 309);
            this.txtVilleAP.MaxLength = 20;
            this.txtVilleAP.Name = "txtVilleAP";
            this.txtVilleAP.ReadOnly = true;
            this.txtVilleAP.Size = new System.Drawing.Size(374, 22);
            this.txtVilleAP.TabIndex = 11;
            // 
            // txtPrenom
            // 
            this.txtPrenom.Location = new System.Drawing.Point(191, 166);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.ReadOnly = true;
            this.txtPrenom.Size = new System.Drawing.Size(374, 22);
            this.txtPrenom.TabIndex = 6;
            // 
            // cboProvinceAP
            // 
            this.cboProvinceAP.Enabled = false;
            this.cboProvinceAP.FormattingEnabled = true;
            this.cboProvinceAP.Location = new System.Drawing.Point(191, 350);
            this.cboProvinceAP.Name = "cboProvinceAP";
            this.cboProvinceAP.Size = new System.Drawing.Size(163, 24);
            this.cboProvinceAP.TabIndex = 12;
            // 
            // lblVille
            // 
            this.lblVille.AutoSize = true;
            this.lblVille.Location = new System.Drawing.Point(26, 315);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(39, 16);
            this.lblVille.TabIndex = 55;
            this.lblVille.Text = "Ville :";
            // 
            // lblRue
            // 
            this.lblRue.AutoSize = true;
            this.lblRue.Location = new System.Drawing.Point(26, 277);
            this.lblRue.Name = "lblRue";
            this.lblRue.Size = new System.Drawing.Size(38, 16);
            this.lblRue.TabIndex = 50;
            this.lblRue.Text = "Rue :";
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(191, 134);
            this.txtNom.Name = "txtNom";
            this.txtNom.ReadOnly = true;
            this.txtNom.Size = new System.Drawing.Size(374, 22);
            this.txtNom.TabIndex = 5;
            // 
            // txtDateAbonnement
            // 
            this.txtDateAbonnement.Location = new System.Drawing.Point(191, 64);
            this.txtDateAbonnement.Name = "txtDateAbonnement";
            this.txtDateAbonnement.ReadOnly = true;
            this.txtDateAbonnement.Size = new System.Drawing.Size(136, 22);
            this.txtDateAbonnement.TabIndex = 19;
            // 
            // tbRemarque
            // 
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRemarque.Location = new System.Drawing.Point(191, 485);
            this.tbRemarque.Margin = new System.Windows.Forms.Padding(2);
            this.tbRemarque.MaxLength = 100;
            this.tbRemarque.Multiline = true;
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.ReadOnly = true;
            this.tbRemarque.Size = new System.Drawing.Size(374, 85);
            this.tbRemarque.TabIndex = 17;
            // 
            // dtpNaissanceAP
            // 
            this.dtpNaissanceAP.Enabled = false;
            this.dtpNaissanceAP.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNaissanceAP.Location = new System.Drawing.Point(464, 192);
            this.dtpNaissanceAP.Name = "dtpNaissanceAP";
            this.dtpNaissanceAP.Size = new System.Drawing.Size(101, 22);
            this.dtpNaissanceAP.TabIndex = 8;
            // 
            // txtIdAbonnement
            // 
            this.txtIdAbonnement.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txtIdAbonnement.Location = new System.Drawing.Point(191, 32);
            this.txtIdAbonnement.Name = "txtIdAbonnement";
            this.txtIdAbonnement.ReadOnly = true;
            this.txtIdAbonnement.Size = new System.Drawing.Size(136, 22);
            this.txtIdAbonnement.TabIndex = 17;
            // 
            // lblNoCivique
            // 
            this.lblNoCivique.AutoSize = true;
            this.lblNoCivique.Location = new System.Drawing.Point(27, 240);
            this.lblNoCivique.Name = "lblNoCivique";
            this.lblNoCivique.Size = new System.Drawing.Size(77, 16);
            this.lblNoCivique.TabIndex = 63;
            this.lblNoCivique.Text = "No civique :";
            // 
            // lblDateAbonnement
            // 
            this.lblDateAbonnement.AutoSize = true;
            this.lblDateAbonnement.Location = new System.Drawing.Point(26, 70);
            this.lblDateAbonnement.Name = "lblDateAbonnement";
            this.lblDateAbonnement.Size = new System.Drawing.Size(145, 16);
            this.lblDateAbonnement.TabIndex = 14;
            this.lblDateAbonnement.Text = "Date de l\'abonnement :";
            // 
            // lblTypeAbonnement
            // 
            this.lblTypeAbonnement.AutoSize = true;
            this.lblTypeAbonnement.Location = new System.Drawing.Point(26, 104);
            this.lblTypeAbonnement.Name = "lblTypeAbonnement";
            this.lblTypeAbonnement.Size = new System.Drawing.Size(134, 16);
            this.lblTypeAbonnement.TabIndex = 13;
            this.lblTypeAbonnement.Text = "Type d\'abonnement :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 432);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 16);
            this.label1.TabIndex = 61;
            this.label1.Text = "Courriel";
            // 
            // lblPrenom
            // 
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.Location = new System.Drawing.Point(27, 168);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(63, 16);
            this.lblPrenom.TabIndex = 6;
            this.lblPrenom.Text = "Prénom : ";
            // 
            // txtCourriel
            // 
            this.txtCourriel.Location = new System.Drawing.Point(191, 426);
            this.txtCourriel.MaxLength = 20;
            this.txtCourriel.Name = "txtCourriel";
            this.txtCourriel.ReadOnly = true;
            this.txtCourriel.Size = new System.Drawing.Size(374, 22);
            this.txtCourriel.TabIndex = 16;
            // 
            // lblCellulaire
            // 
            this.lblCellulaire.AutoSize = true;
            this.lblCellulaire.Location = new System.Drawing.Point(349, 396);
            this.lblCellulaire.Name = "lblCellulaire";
            this.lblCellulaire.Size = new System.Drawing.Size(69, 16);
            this.lblCellulaire.TabIndex = 59;
            this.lblCellulaire.Text = "Cellulaire :";
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(27, 132);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(42, 16);
            this.lblNom.TabIndex = 3;
            this.lblNom.Text = "Nom :";
            // 
            // lblIdAbonement
            // 
            this.lblIdAbonement.AutoSize = true;
            this.lblIdAbonement.Location = new System.Drawing.Point(26, 38);
            this.lblIdAbonement.Name = "lblIdAbonement";
            this.lblIdAbonement.Size = new System.Drawing.Size(76, 16);
            this.lblIdAbonement.TabIndex = 2;
            this.lblIdAbonement.Text = "ID Abonné :";
            // 
            // lblSexe
            // 
            this.lblSexe.AutoSize = true;
            this.lblSexe.Location = new System.Drawing.Point(26, 203);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(41, 16);
            this.lblSexe.TabIndex = 48;
            this.lblSexe.Text = "Sexe ";
            // 
            // cboSexeAP
            // 
            this.cboSexeAP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSexeAP.Enabled = false;
            this.cboSexeAP.FormattingEnabled = true;
            this.cboSexeAP.ItemHeight = 16;
            this.cboSexeAP.Location = new System.Drawing.Point(191, 194);
            this.cboSexeAP.Name = "cboSexeAP";
            this.cboSexeAP.Size = new System.Drawing.Size(112, 24);
            this.cboSexeAP.TabIndex = 51;
            // 
            // errMAJAbonne
            // 
            this.errMAJAbonne.ContainerControl = this;
            // 
            // grpEnfants
            // 
            this.grpEnfants.Controls.Add(this.dgEnfants);
            this.grpEnfants.Controls.Add(this.nudNbEnfants);
            this.grpEnfants.Controls.Add(this.lblEnfants);
            this.grpEnfants.Enabled = false;
            this.grpEnfants.Location = new System.Drawing.Point(635, 410);
            this.grpEnfants.Name = "grpEnfants";
            this.grpEnfants.Size = new System.Drawing.Size(650, 226);
            this.grpEnfants.TabIndex = 51;
            this.grpEnfants.TabStop = false;
            this.grpEnfants.Text = "Enfant(s)";
            this.grpEnfants.Visible = false;
            // 
            // dgEnfants
            // 
            this.dgEnfants.AllowUserToAddRows = false;
            this.dgEnfants.AllowUserToDeleteRows = false;
            this.dgEnfants.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgEnfants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgEnfants.Location = new System.Drawing.Point(19, 63);
            this.dgEnfants.Name = "dgEnfants";
            this.dgEnfants.RowHeadersVisible = false;
            this.dgEnfants.RowHeadersWidth = 51;
            this.dgEnfants.RowTemplate.Height = 24;
            this.dgEnfants.Size = new System.Drawing.Size(601, 137);
            this.dgEnfants.TabIndex = 45;
            // 
            // nudNbEnfants
            // 
            this.nudNbEnfants.Location = new System.Drawing.Point(168, 35);
            this.nudNbEnfants.Name = "nudNbEnfants";
            this.nudNbEnfants.ReadOnly = true;
            this.nudNbEnfants.Size = new System.Drawing.Size(61, 22);
            this.nudNbEnfants.TabIndex = 23;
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
            // grpConjoint
            // 
            this.grpConjoint.Controls.Add(this.lblIdCJ);
            this.grpConjoint.Controls.Add(this.cboSexeCJ);
            this.grpConjoint.Controls.Add(this.txtdConjoint);
            this.grpConjoint.Controls.Add(this.label3);
            this.grpConjoint.Controls.Add(this.txtRqCJ);
            this.grpConjoint.Controls.Add(this.lblRemarque);
            this.grpConjoint.Controls.Add(this.lblDateNaissanceCJ);
            this.grpConjoint.Controls.Add(this.dtpNaissanceCJ);
            this.grpConjoint.Controls.Add(this.lblNomCJ);
            this.grpConjoint.Controls.Add(this.txtNomCJ);
            this.grpConjoint.Controls.Add(this.lblPrenomCJ);
            this.grpConjoint.Controls.Add(this.txtPrenomCJ);
            this.grpConjoint.Location = new System.Drawing.Point(635, 162);
            this.grpConjoint.Name = "grpConjoint";
            this.grpConjoint.Size = new System.Drawing.Size(650, 242);
            this.grpConjoint.TabIndex = 50;
            this.grpConjoint.TabStop = false;
            this.grpConjoint.Text = "Conjoint(e)";
            this.grpConjoint.Visible = false;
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
            this.cboSexeCJ.Enabled = false;
            this.cboSexeCJ.FormattingEnabled = true;
            this.cboSexeCJ.Location = new System.Drawing.Point(362, 131);
            this.cboSexeCJ.Name = "cboSexeCJ";
            this.cboSexeCJ.Size = new System.Drawing.Size(123, 24);
            this.cboSexeCJ.TabIndex = 21;
            // 
            // txtdConjoint
            // 
            this.txtdConjoint.Location = new System.Drawing.Point(5, 37);
            this.txtdConjoint.Name = "txtdConjoint";
            this.txtdConjoint.ReadOnly = true;
            this.txtdConjoint.Size = new System.Drawing.Size(212, 22);
            this.txtdConjoint.TabIndex = 18;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(318, 137);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 16);
            this.label3.TabIndex = 46;
            this.label3.Text = "Sexe";
            // 
            // txtRqCJ
            // 
            this.txtRqCJ.Location = new System.Drawing.Point(147, 176);
            this.txtRqCJ.MaxLength = 100;
            this.txtRqCJ.Multiline = true;
            this.txtRqCJ.Name = "txtRqCJ";
            this.txtRqCJ.ReadOnly = true;
            this.txtRqCJ.Size = new System.Drawing.Size(449, 54);
            this.txtRqCJ.TabIndex = 22;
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
            this.dtpNaissanceCJ.Enabled = false;
            this.dtpNaissanceCJ.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNaissanceCJ.Location = new System.Drawing.Point(147, 132);
            this.dtpNaissanceCJ.Name = "dtpNaissanceCJ";
            this.dtpNaissanceCJ.Size = new System.Drawing.Size(112, 22);
            this.dtpNaissanceCJ.TabIndex = 20;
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
            this.txtNomCJ.ReadOnly = true;
            this.txtNomCJ.Size = new System.Drawing.Size(254, 22);
            this.txtNomCJ.TabIndex = 18;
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
            this.txtPrenomCJ.ReadOnly = true;
            this.txtPrenomCJ.Size = new System.Drawing.Size(271, 22);
            this.txtPrenomCJ.TabIndex = 19;
            // 
            // frmMAJAbonne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1302, 812);
            this.Controls.Add(this.grpEnfants);
            this.Controls.Add(this.grpConjoint);
            this.Controls.Add(this.grpInfos);
            this.Controls.Add(this.grpRSelect);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmMAJAbonne";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mise à jour des abonnés (Prinicpal et Dépendants) - Club de golf";
            this.Load += new System.EventHandler(this.frmMAJAbonne_Load);
            this.grpRSelect.ResumeLayout(false);
            this.grpRSelect.PerformLayout();
            this.grpInfos.ResumeLayout(false);
            this.grpInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupNoCiviqueAP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errMAJAbonne)).EndInit();
            this.grpEnfants.ResumeLayout(false);
            this.grpEnfants.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgEnfants)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNbEnfants)).EndInit();
            this.grpConjoint.ResumeLayout(false);
            this.grpConjoint.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpRSelect;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.ComboBox cboAbonnement;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Label lblAbonnementTrouve;
        private System.Windows.Forms.Label lblRechercher;
        private System.Windows.Forms.GroupBox grpInfos;
        private System.Windows.Forms.TextBox txtDateAbonnement;
        private System.Windows.Forms.TextBox txtIdAbonnement;
        private System.Windows.Forms.Label lblDateAbonnement;
        private System.Windows.Forms.Label lblTypeAbonnement;
        private System.Windows.Forms.Label lblIdAbonement;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.NumericUpDown nupNoCiviqueAP;
        private System.Windows.Forms.MaskedTextBox mtxtCellulaire;
        private System.Windows.Forms.MaskedTextBox mtxtTelephone;
        private System.Windows.Forms.MaskedTextBox mtxtCodePostal;
        private System.Windows.Forms.TextBox tbRemarque;
        private System.Windows.Forms.Label lblNoCivique;
        private System.Windows.Forms.ComboBox cboProvinceAP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCourriel;
        private System.Windows.Forms.Label lblCellulaire;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.Label lblCodePostal;
        private System.Windows.Forms.Label lblSexe;
        private System.Windows.Forms.Label lblProvince;
        private System.Windows.Forms.ComboBox cboSexeAP;
        private System.Windows.Forms.Label lblVille;
        private System.Windows.Forms.Label lblDateNaissanceAP;
        private System.Windows.Forms.TextBox txtVilleAP;
        private System.Windows.Forms.DateTimePicker dtpNaissanceAP;
        private System.Windows.Forms.Label lblRue;
        private System.Windows.Forms.TextBox txtRueAP;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ErrorProvider errMAJAbonne;
        private System.Windows.Forms.GroupBox grpEnfants;
        private System.Windows.Forms.DataGridView dgEnfants;
        private System.Windows.Forms.NumericUpDown nudNbEnfants;
        private System.Windows.Forms.Label lblEnfants;
        private System.Windows.Forms.GroupBox grpConjoint;
        private System.Windows.Forms.Label lblIdCJ;
        private System.Windows.Forms.ComboBox cboSexeCJ;
        private System.Windows.Forms.TextBox txtdConjoint;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtRqCJ;
        private System.Windows.Forms.Label lblRemarque;
        private System.Windows.Forms.Label lblDateNaissanceCJ;
        private System.Windows.Forms.DateTimePicker dtpNaissanceCJ;
        private System.Windows.Forms.Label lblNomCJ;
        private System.Windows.Forms.TextBox txtNomCJ;
        private System.Windows.Forms.Label lblPrenomCJ;
        private System.Windows.Forms.TextBox txtPrenomCJ;
        private System.Windows.Forms.ComboBox cboTypeAbonnement;
    }
}