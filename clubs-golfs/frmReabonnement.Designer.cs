namespace clubs_golfs
{
    partial class frmReabonnement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReabonnement));
            this.grpRSelect = new System.Windows.Forms.GroupBox();
            this.btnRechercher = new System.Windows.Forms.Button();
            this.cboAbonnement = new System.Windows.Forms.ComboBox();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblRechercher = new System.Windows.Forms.Label();
            this.grpInfos = new System.Windows.Forms.GroupBox();
            this.txtProchainEligible = new System.Windows.Forms.TextBox();
            this.lblProRen = new System.Windows.Forms.Label();
            this.txtDernierReabonnement = new System.Windows.Forms.TextBox();
            this.txtCourriel = new System.Windows.Forms.TextBox();
            this.txtCellulaire = new System.Windows.Forms.TextBox();
            this.txtTelephone = new System.Windows.Forms.TextBox();
            this.txtCodePostal = new System.Windows.Forms.TextBox();
            this.txtProvince = new System.Windows.Forms.TextBox();
            this.txtVille = new System.Windows.Forms.TextBox();
            this.txtAdresse = new System.Windows.Forms.TextBox();
            this.txtDateNaissance = new System.Windows.Forms.TextBox();
            this.lblSexe = new System.Windows.Forms.Label();
            this.txtSexe = new System.Windows.Forms.TextBox();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.txtDateAbonnement = new System.Windows.Forms.TextBox();
            this.txtTypeAbonnement = new System.Windows.Forms.TextBox();
            this.txtIdAbonnement = new System.Windows.Forms.TextBox();
            this.dgDependants = new System.Windows.Forms.DataGridView();
            this.lblDateNaissance = new System.Windows.Forms.Label();
            this.lblDateAbonnement = new System.Windows.Forms.Label();
            this.lblTypeAbonnement = new System.Windows.Forms.Label();
            this.lblCodePostal = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCourriel = new System.Windows.Forms.Label();
            this.lblCellulaire = new System.Windows.Forms.Label();
            this.lblVille = new System.Windows.Forms.Label();
            this.lblPrenom = new System.Windows.Forms.Label();
            this.lblDernierReabonnement = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.lblAdresse = new System.Windows.Forms.Label();
            this.lblIdAbonement = new System.Windows.Forms.Label();
            this.lblTel = new System.Windows.Forms.Label();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.dtpDateRenouvellement = new System.Windows.Forms.DateTimePicker();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.lblDateReabonnement = new System.Windows.Forms.Label();
            this.checkRemarque = new System.Windows.Forms.CheckBox();
            this.btnAnnulerReabonnement = new System.Windows.Forms.Button();
            this.btnEnregistrerReabonnement = new System.Windows.Forms.Button();
            this.errReabonnement = new System.Windows.Forms.ErrorProvider(this.components);
            this.grpRSelect.SuspendLayout();
            this.grpInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDependants)).BeginInit();
            this.grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errReabonnement)).BeginInit();
            this.SuspendLayout();
            // 
            // grpRSelect
            // 
            this.grpRSelect.Controls.Add(this.btnRechercher);
            this.grpRSelect.Controls.Add(this.cboAbonnement);
            this.grpRSelect.Controls.Add(this.txtRecherche);
            this.grpRSelect.Controls.Add(this.label2);
            this.grpRSelect.Controls.Add(this.lblRechercher);
            this.grpRSelect.Location = new System.Drawing.Point(26, 21);
            this.grpRSelect.Name = "grpRSelect";
            this.grpRSelect.Size = new System.Drawing.Size(973, 106);
            this.grpRSelect.TabIndex = 0;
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(26, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Abonnement trouvé :";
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
            this.grpInfos.Controls.Add(this.txtProchainEligible);
            this.grpInfos.Controls.Add(this.lblProRen);
            this.grpInfos.Controls.Add(this.txtDernierReabonnement);
            this.grpInfos.Controls.Add(this.txtCourriel);
            this.grpInfos.Controls.Add(this.txtCellulaire);
            this.grpInfos.Controls.Add(this.txtTelephone);
            this.grpInfos.Controls.Add(this.txtCodePostal);
            this.grpInfos.Controls.Add(this.txtProvince);
            this.grpInfos.Controls.Add(this.txtVille);
            this.grpInfos.Controls.Add(this.txtAdresse);
            this.grpInfos.Controls.Add(this.txtDateNaissance);
            this.grpInfos.Controls.Add(this.lblSexe);
            this.grpInfos.Controls.Add(this.txtSexe);
            this.grpInfos.Controls.Add(this.txtPrenom);
            this.grpInfos.Controls.Add(this.txtNom);
            this.grpInfos.Controls.Add(this.txtDateAbonnement);
            this.grpInfos.Controls.Add(this.txtTypeAbonnement);
            this.grpInfos.Controls.Add(this.txtIdAbonnement);
            this.grpInfos.Controls.Add(this.dgDependants);
            this.grpInfos.Controls.Add(this.lblDateNaissance);
            this.grpInfos.Controls.Add(this.lblDateAbonnement);
            this.grpInfos.Controls.Add(this.lblTypeAbonnement);
            this.grpInfos.Controls.Add(this.lblCodePostal);
            this.grpInfos.Controls.Add(this.label1);
            this.grpInfos.Controls.Add(this.lblCourriel);
            this.grpInfos.Controls.Add(this.lblCellulaire);
            this.grpInfos.Controls.Add(this.lblVille);
            this.grpInfos.Controls.Add(this.lblPrenom);
            this.grpInfos.Controls.Add(this.lblDernierReabonnement);
            this.grpInfos.Controls.Add(this.lblNom);
            this.grpInfos.Controls.Add(this.lblAdresse);
            this.grpInfos.Controls.Add(this.lblIdAbonement);
            this.grpInfos.Controls.Add(this.lblTel);
            this.grpInfos.Location = new System.Drawing.Point(26, 133);
            this.grpInfos.Name = "grpInfos";
            this.grpInfos.Size = new System.Drawing.Size(973, 350);
            this.grpInfos.TabIndex = 1;
            this.grpInfos.TabStop = false;
            this.grpInfos.Text = "Informations de l\'abonnement (Lecture seule)";
            // 
            // txtProchainEligible
            // 
            this.txtProchainEligible.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProchainEligible.Location = new System.Drawing.Point(522, 192);
            this.txtProchainEligible.Name = "txtProchainEligible";
            this.txtProchainEligible.ReadOnly = true;
            this.txtProchainEligible.Size = new System.Drawing.Size(208, 22);
            this.txtProchainEligible.TabIndex = 34;
            // 
            // lblProRen
            // 
            this.lblProRen.AutoSize = true;
            this.lblProRen.Location = new System.Drawing.Point(305, 195);
            this.lblProRen.Name = "lblProRen";
            this.lblProRen.Size = new System.Drawing.Size(211, 16);
            this.lblProRen.TabIndex = 33;
            this.lblProRen.Text = "Prochain renouvellement éligible : ";
            // 
            // txtDernierReabonnement
            // 
            this.txtDernierReabonnement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDernierReabonnement.Location = new System.Drawing.Point(179, 192);
            this.txtDernierReabonnement.Name = "txtDernierReabonnement";
            this.txtDernierReabonnement.ReadOnly = true;
            this.txtDernierReabonnement.Size = new System.Drawing.Size(104, 22);
            this.txtDernierReabonnement.TabIndex = 32;
            // 
            // txtCourriel
            // 
            this.txtCourriel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCourriel.Location = new System.Drawing.Point(640, 142);
            this.txtCourriel.Name = "txtCourriel";
            this.txtCourriel.ReadOnly = true;
            this.txtCourriel.Size = new System.Drawing.Size(322, 22);
            this.txtCourriel.TabIndex = 31;
            // 
            // txtCellulaire
            // 
            this.txtCellulaire.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCellulaire.Location = new System.Drawing.Point(382, 142);
            this.txtCellulaire.Name = "txtCellulaire";
            this.txtCellulaire.ReadOnly = true;
            this.txtCellulaire.Size = new System.Drawing.Size(136, 22);
            this.txtCellulaire.TabIndex = 30;
            // 
            // txtTelephone
            // 
            this.txtTelephone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelephone.Location = new System.Drawing.Point(120, 142);
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.ReadOnly = true;
            this.txtTelephone.Size = new System.Drawing.Size(136, 22);
            this.txtTelephone.TabIndex = 29;
            // 
            // txtCodePostal
            // 
            this.txtCodePostal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCodePostal.Location = new System.Drawing.Point(826, 104);
            this.txtCodePostal.Name = "txtCodePostal";
            this.txtCodePostal.ReadOnly = true;
            this.txtCodePostal.Size = new System.Drawing.Size(136, 22);
            this.txtCodePostal.TabIndex = 28;
            // 
            // txtProvince
            // 
            this.txtProvince.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProvince.Location = new System.Drawing.Point(639, 104);
            this.txtProvince.Name = "txtProvince";
            this.txtProvince.ReadOnly = true;
            this.txtProvince.Size = new System.Drawing.Size(59, 22);
            this.txtProvince.TabIndex = 27;
            // 
            // txtVille
            // 
            this.txtVille.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVille.Location = new System.Drawing.Point(409, 104);
            this.txtVille.Name = "txtVille";
            this.txtVille.ReadOnly = true;
            this.txtVille.Size = new System.Drawing.Size(136, 22);
            this.txtVille.TabIndex = 26;
            // 
            // txtAdresse
            // 
            this.txtAdresse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdresse.Location = new System.Drawing.Point(119, 104);
            this.txtAdresse.Name = "txtAdresse";
            this.txtAdresse.ReadOnly = true;
            this.txtAdresse.Size = new System.Drawing.Size(229, 22);
            this.txtAdresse.TabIndex = 25;
            // 
            // txtDateNaissance
            // 
            this.txtDateNaissance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDateNaissance.Location = new System.Drawing.Point(825, 68);
            this.txtDateNaissance.Name = "txtDateNaissance";
            this.txtDateNaissance.ReadOnly = true;
            this.txtDateNaissance.Size = new System.Drawing.Size(136, 22);
            this.txtDateNaissance.TabIndex = 24;
            // 
            // lblSexe
            // 
            this.lblSexe.AutoSize = true;
            this.lblSexe.Location = new System.Drawing.Point(547, 71);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(44, 16);
            this.lblSexe.TabIndex = 23;
            this.lblSexe.Text = "Sexe :";
            // 
            // txtSexe
            // 
            this.txtSexe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSexe.Location = new System.Drawing.Point(597, 68);
            this.txtSexe.Name = "txtSexe";
            this.txtSexe.ReadOnly = true;
            this.txtSexe.Size = new System.Drawing.Size(48, 22);
            this.txtSexe.TabIndex = 22;
            // 
            // txtPrenom
            // 
            this.txtPrenom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrenom.Location = new System.Drawing.Point(381, 65);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.ReadOnly = true;
            this.txtPrenom.Size = new System.Drawing.Size(136, 22);
            this.txtPrenom.TabIndex = 21;
            // 
            // txtNom
            // 
            this.txtNom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNom.Location = new System.Drawing.Point(118, 65);
            this.txtNom.Name = "txtNom";
            this.txtNom.ReadOnly = true;
            this.txtNom.Size = new System.Drawing.Size(136, 22);
            this.txtNom.TabIndex = 20;
            // 
            // txtDateAbonnement
            // 
            this.txtDateAbonnement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDateAbonnement.Location = new System.Drawing.Point(825, 32);
            this.txtDateAbonnement.Name = "txtDateAbonnement";
            this.txtDateAbonnement.ReadOnly = true;
            this.txtDateAbonnement.Size = new System.Drawing.Size(136, 22);
            this.txtDateAbonnement.TabIndex = 19;
            // 
            // txtTypeAbonnement
            // 
            this.txtTypeAbonnement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTypeAbonnement.Location = new System.Drawing.Point(426, 31);
            this.txtTypeAbonnement.Name = "txtTypeAbonnement";
            this.txtTypeAbonnement.ReadOnly = true;
            this.txtTypeAbonnement.Size = new System.Drawing.Size(219, 22);
            this.txtTypeAbonnement.TabIndex = 18;
            // 
            // txtIdAbonnement
            // 
            this.txtIdAbonnement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIdAbonnement.ForeColor = System.Drawing.SystemColors.ScrollBar;
            this.txtIdAbonnement.Location = new System.Drawing.Point(118, 31);
            this.txtIdAbonnement.Name = "txtIdAbonnement";
            this.txtIdAbonnement.ReadOnly = true;
            this.txtIdAbonnement.Size = new System.Drawing.Size(136, 22);
            this.txtIdAbonnement.TabIndex = 17;
            // 
            // dgDependants
            // 
            this.dgDependants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDependants.Location = new System.Drawing.Point(29, 230);
            this.dgDependants.Name = "dgDependants";
            this.dgDependants.RowHeadersWidth = 51;
            this.dgDependants.RowTemplate.Height = 24;
            this.dgDependants.Size = new System.Drawing.Size(926, 114);
            this.dgDependants.TabIndex = 16;
            // 
            // lblDateNaissance
            // 
            this.lblDateNaissance.AutoSize = true;
            this.lblDateNaissance.Location = new System.Drawing.Point(665, 71);
            this.lblDateNaissance.Name = "lblDateNaissance";
            this.lblDateNaissance.Size = new System.Drawing.Size(126, 16);
            this.lblDateNaissance.TabIndex = 15;
            this.lblDateNaissance.Text = "Date de naissance :";
            // 
            // lblDateAbonnement
            // 
            this.lblDateAbonnement.AutoSize = true;
            this.lblDateAbonnement.Location = new System.Drawing.Point(665, 38);
            this.lblDateAbonnement.Name = "lblDateAbonnement";
            this.lblDateAbonnement.Size = new System.Drawing.Size(145, 16);
            this.lblDateAbonnement.TabIndex = 14;
            this.lblDateAbonnement.Text = "Date de l\'abonnement :";
            // 
            // lblTypeAbonnement
            // 
            this.lblTypeAbonnement.AutoSize = true;
            this.lblTypeAbonnement.Location = new System.Drawing.Point(281, 37);
            this.lblTypeAbonnement.Name = "lblTypeAbonnement";
            this.lblTypeAbonnement.Size = new System.Drawing.Size(137, 16);
            this.lblTypeAbonnement.TabIndex = 13;
            this.lblTypeAbonnement.Text = "Type d\'abonnement : ";
            // 
            // lblCodePostal
            // 
            this.lblCodePostal.AutoSize = true;
            this.lblCodePostal.Location = new System.Drawing.Point(721, 110);
            this.lblCodePostal.Name = "lblCodePostal";
            this.lblCodePostal.Size = new System.Drawing.Size(89, 16);
            this.lblCodePostal.TabIndex = 12;
            this.lblCodePostal.Text = "Code postal : ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(563, 110);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Province : ";
            // 
            // lblCourriel
            // 
            this.lblCourriel.AutoSize = true;
            this.lblCourriel.Location = new System.Drawing.Point(563, 148);
            this.lblCourriel.Name = "lblCourriel";
            this.lblCourriel.Size = new System.Drawing.Size(59, 16);
            this.lblCourriel.TabIndex = 10;
            this.lblCourriel.Text = "Courriel :";
            // 
            // lblCellulaire
            // 
            this.lblCellulaire.AutoSize = true;
            this.lblCellulaire.Location = new System.Drawing.Point(299, 148);
            this.lblCellulaire.Name = "lblCellulaire";
            this.lblCellulaire.Size = new System.Drawing.Size(69, 16);
            this.lblCellulaire.TabIndex = 9;
            this.lblCellulaire.Text = "Cellulaire :";
            // 
            // lblVille
            // 
            this.lblVille.AutoSize = true;
            this.lblVille.Location = new System.Drawing.Point(353, 110);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(39, 16);
            this.lblVille.TabIndex = 7;
            this.lblVille.Text = "Ville :";
            // 
            // lblPrenom
            // 
            this.lblPrenom.AutoSize = true;
            this.lblPrenom.Location = new System.Drawing.Point(305, 71);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(63, 16);
            this.lblPrenom.TabIndex = 6;
            this.lblPrenom.Text = "Prénom : ";
            // 
            // lblDernierReabonnement
            // 
            this.lblDernierReabonnement.AutoSize = true;
            this.lblDernierReabonnement.Location = new System.Drawing.Point(26, 195);
            this.lblDernierReabonnement.Name = "lblDernierReabonnement";
            this.lblDernierReabonnement.Size = new System.Drawing.Size(147, 16);
            this.lblDernierReabonnement.TabIndex = 8;
            this.lblDernierReabonnement.Text = "Dernier réabonnement :";
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(26, 74);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(42, 16);
            this.lblNom.TabIndex = 3;
            this.lblNom.Text = "Nom :";
            // 
            // lblAdresse
            // 
            this.lblAdresse.AutoSize = true;
            this.lblAdresse.Location = new System.Drawing.Point(26, 110);
            this.lblAdresse.Name = "lblAdresse";
            this.lblAdresse.Size = new System.Drawing.Size(64, 16);
            this.lblAdresse.TabIndex = 4;
            this.lblAdresse.Text = "Adresse :";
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
            // lblTel
            // 
            this.lblTel.AutoSize = true;
            this.lblTel.Location = new System.Drawing.Point(26, 148);
            this.lblTel.Name = "lblTel";
            this.lblTel.Size = new System.Drawing.Size(79, 16);
            this.lblTel.TabIndex = 5;
            this.lblTel.Text = "Téléphone :";
            // 
            // grpDetails
            // 
            this.grpDetails.Controls.Add(this.dtpDateRenouvellement);
            this.grpDetails.Controls.Add(this.tbRemarque);
            this.grpDetails.Controls.Add(this.lblDateReabonnement);
            this.grpDetails.Controls.Add(this.checkRemarque);
            this.grpDetails.Location = new System.Drawing.Point(26, 489);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(973, 145);
            this.grpDetails.TabIndex = 2;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "Détails du réabonnement";
            // 
            // dtpDateRenouvellement
            // 
            this.dtpDateRenouvellement.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateRenouvellement.Location = new System.Drawing.Point(176, 23);
            this.dtpDateRenouvellement.Name = "dtpDateRenouvellement";
            this.dtpDateRenouvellement.Size = new System.Drawing.Size(107, 22);
            this.dtpDateRenouvellement.TabIndex = 42;
            // 
            // tbRemarque
            // 
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRemarque.Location = new System.Drawing.Point(30, 55);
            this.tbRemarque.Margin = new System.Windows.Forms.Padding(2);
            this.tbRemarque.MaxLength = 100;
            this.tbRemarque.Multiline = true;
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.Size = new System.Drawing.Size(925, 67);
            this.tbRemarque.TabIndex = 41;
            // 
            // lblDateReabonnement
            // 
            this.lblDateReabonnement.AutoSize = true;
            this.lblDateReabonnement.Location = new System.Drawing.Point(26, 27);
            this.lblDateReabonnement.Name = "lblDateReabonnement";
            this.lblDateReabonnement.Size = new System.Drawing.Size(151, 16);
            this.lblDateReabonnement.TabIndex = 17;
            this.lblDateReabonnement.Text = "Date de réabonnement :";
            // 
            // checkRemarque
            // 
            this.checkRemarque.AutoSize = true;
            this.checkRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkRemarque.Location = new System.Drawing.Point(308, 24);
            this.checkRemarque.Margin = new System.Windows.Forms.Padding(2);
            this.checkRemarque.Name = "checkRemarque";
            this.checkRemarque.Size = new System.Drawing.Size(331, 24);
            this.checkRemarque.TabIndex = 40;
            this.checkRemarque.Text = "Ajouter une remarque pour ce réabonnement";
            this.checkRemarque.UseVisualStyleBackColor = true;
            this.checkRemarque.CheckedChanged += new System.EventHandler(this.checkRemarque_CheckedChanged);
            // 
            // btnAnnulerReabonnement
            // 
            this.btnAnnulerReabonnement.BackColor = System.Drawing.Color.Red;
            this.btnAnnulerReabonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnulerReabonnement.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAnnulerReabonnement.Location = new System.Drawing.Point(774, 639);
            this.btnAnnulerReabonnement.Margin = new System.Windows.Forms.Padding(2);
            this.btnAnnulerReabonnement.Name = "btnAnnulerReabonnement";
            this.btnAnnulerReabonnement.Size = new System.Drawing.Size(208, 38);
            this.btnAnnulerReabonnement.TabIndex = 47;
            this.btnAnnulerReabonnement.Text = "Annuler";
            this.btnAnnulerReabonnement.UseVisualStyleBackColor = false;
            this.btnAnnulerReabonnement.Click += new System.EventHandler(this.btnAnnulerReabonnement_Click);
            // 
            // btnEnregistrerReabonnement
            // 
            this.btnEnregistrerReabonnement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(77)))), ((int)(((byte)(35)))));
            this.btnEnregistrerReabonnement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnregistrerReabonnement.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEnregistrerReabonnement.Location = new System.Drawing.Point(549, 639);
            this.btnEnregistrerReabonnement.Margin = new System.Windows.Forms.Padding(2);
            this.btnEnregistrerReabonnement.Name = "btnEnregistrerReabonnement";
            this.btnEnregistrerReabonnement.Size = new System.Drawing.Size(208, 38);
            this.btnEnregistrerReabonnement.TabIndex = 46;
            this.btnEnregistrerReabonnement.Text = "Enregistrer";
            this.btnEnregistrerReabonnement.UseVisualStyleBackColor = false;
            this.btnEnregistrerReabonnement.Click += new System.EventHandler(this.btnEnregistrerReabonnement_Click);
            // 
            // errReabonnement
            // 
            this.errReabonnement.ContainerControl = this;
            // 
            // frmReabonnement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1039, 691);
            this.Controls.Add(this.btnAnnulerReabonnement);
            this.Controls.Add(this.btnEnregistrerReabonnement);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.grpInfos);
            this.Controls.Add(this.grpRSelect);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmReabonnement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Réabonnement d\'un membre - Club de golf";
            this.Load += new System.EventHandler(this.frmReabonnement_Load);
            this.grpRSelect.ResumeLayout(false);
            this.grpRSelect.PerformLayout();
            this.grpInfos.ResumeLayout(false);
            this.grpInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDependants)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errReabonnement)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpRSelect;
        private System.Windows.Forms.GroupBox grpInfos;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblVille;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.Label lblIdAbonement;
        private System.Windows.Forms.Label lblRechercher;
        private System.Windows.Forms.Label lblDernierReabonnement;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblAdresse;
        private System.Windows.Forms.Label lblTel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCourriel;
        private System.Windows.Forms.Label lblCellulaire;
        private System.Windows.Forms.DataGridView dgDependants;
        private System.Windows.Forms.Label lblDateNaissance;
        private System.Windows.Forms.Label lblDateAbonnement;
        private System.Windows.Forms.Label lblTypeAbonnement;
        private System.Windows.Forms.Label lblCodePostal;
        private System.Windows.Forms.Label lblDateReabonnement;
        private System.Windows.Forms.TextBox tbRemarque;
        private System.Windows.Forms.CheckBox checkRemarque;
        private System.Windows.Forms.TextBox txtRecherche;

        private System.Windows.Forms.ComboBox cboAbonnement;
        private System.Windows.Forms.TextBox txtDateNaissance;
        private System.Windows.Forms.Label lblSexe;
        private System.Windows.Forms.TextBox txtSexe;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.TextBox txtDateAbonnement;
        private System.Windows.Forms.TextBox txtTypeAbonnement;
        private System.Windows.Forms.TextBox txtIdAbonnement;
        private System.Windows.Forms.TextBox txtCellulaire;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.TextBox txtCodePostal;
        private System.Windows.Forms.TextBox txtProvince;
        private System.Windows.Forms.TextBox txtVille;
        private System.Windows.Forms.TextBox txtAdresse;
        private System.Windows.Forms.TextBox txtDernierReabonnement;
        private System.Windows.Forms.TextBox txtCourriel;
        private System.Windows.Forms.TextBox txtProchainEligible;
        private System.Windows.Forms.Label lblProRen;
        private System.Windows.Forms.DateTimePicker dtpDateRenouvellement;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.Button btnAnnulerReabonnement;
        private System.Windows.Forms.Button btnEnregistrerReabonnement;
        private System.Windows.Forms.ErrorProvider errReabonnement;
    }
}