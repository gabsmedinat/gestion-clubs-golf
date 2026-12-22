namespace clubs_golfs
{
    partial class frmFicheEmploye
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFicheEmploye));
            this.grpIdentite = new System.Windows.Forms.GroupBox();
            this.dtpNaissanceEmp = new System.Windows.Forms.DateTimePicker();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.cboSexe = new System.Windows.Forms.ComboBox();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.txtNoEmp = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtCourriel = new System.Windows.Forms.TextBox();
            this.txtRue = new System.Windows.Forms.TextBox();
            this.mtxtCodePostal = new System.Windows.Forms.MaskedTextBox();
            this.txtVille = new System.Windows.Forms.TextBox();
            this.mtxtCellulaire = new System.Windows.Forms.MaskedTextBox();
            this.nudNoCivique = new System.Windows.Forms.NumericUpDown();
            this.mtxtTelephone = new System.Windows.Forms.MaskedTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cboProvince = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtRemarque = new System.Windows.Forms.TextBox();
            this.txtMotDePasse = new System.Windows.Forms.TextBox();
            this.checkRemarque = new System.Windows.Forms.CheckBox();
            this.label16 = new System.Windows.Forms.Label();
            this.nudSalaire = new System.Windows.Forms.NumericUpDown();
            this.label15 = new System.Windows.Forms.Label();
            this.cboTypeEmploye = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.grpIdentite.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNoCivique)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalaire)).BeginInit();
            this.SuspendLayout();
            // 
            // grpIdentite
            // 
            this.grpIdentite.Controls.Add(this.dtpNaissanceEmp);
            this.grpIdentite.Controls.Add(this.txtPrenom);
            this.grpIdentite.Controls.Add(this.cboSexe);
            this.grpIdentite.Controls.Add(this.txtNom);
            this.grpIdentite.Controls.Add(this.txtNoEmp);
            this.grpIdentite.Controls.Add(this.label5);
            this.grpIdentite.Controls.Add(this.label4);
            this.grpIdentite.Controls.Add(this.label3);
            this.grpIdentite.Controls.Add(this.label2);
            this.grpIdentite.Controls.Add(this.label1);
            this.grpIdentite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpIdentite.Location = new System.Drawing.Point(20, 49);
            this.grpIdentite.Name = "grpIdentite";
            this.grpIdentite.Size = new System.Drawing.Size(732, 199);
            this.grpIdentite.TabIndex = 0;
            this.grpIdentite.TabStop = false;
            this.grpIdentite.Text = "Identité";
            // 
            // dtpNaissanceEmp
            // 
            this.dtpNaissanceEmp.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNaissanceEmp.Location = new System.Drawing.Point(351, 158);
            this.dtpNaissanceEmp.Name = "dtpNaissanceEmp";
            this.dtpNaissanceEmp.Size = new System.Drawing.Size(101, 27);
            this.dtpNaissanceEmp.TabIndex = 4;
            // 
            // txtPrenom
            // 
            this.txtPrenom.Location = new System.Drawing.Point(351, 105);
            this.txtPrenom.MaxLength = 50;
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(249, 27);
            this.txtPrenom.TabIndex = 2;
            // 
            // cboSexe
            // 
            this.cboSexe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSexe.FormattingEnabled = true;
            this.cboSexe.Location = new System.Drawing.Point(20, 158);
            this.cboSexe.Name = "cboSexe";
            this.cboSexe.Size = new System.Drawing.Size(112, 28);
            this.cboSexe.TabIndex = 3;
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(20, 105);
            this.txtNom.MaxLength = 50;
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(247, 27);
            this.txtNom.TabIndex = 1;
            // 
            // txtNoEmp
            // 
            this.txtNoEmp.Location = new System.Drawing.Point(20, 47);
            this.txtNoEmp.Name = "txtNoEmp";
            this.txtNoEmp.ReadOnly = true;
            this.txtNoEmp.Size = new System.Drawing.Size(100, 27);
            this.txtNoEmp.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(348, 139);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Date de naissance";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(348, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Prénom";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(17, 139);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Sexe";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(17, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nom";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(17, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "N° employé";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtCourriel);
            this.groupBox2.Controls.Add(this.txtRue);
            this.groupBox2.Controls.Add(this.mtxtCodePostal);
            this.groupBox2.Controls.Add(this.txtVille);
            this.groupBox2.Controls.Add(this.mtxtCellulaire);
            this.groupBox2.Controls.Add(this.nudNoCivique);
            this.groupBox2.Controls.Add(this.mtxtTelephone);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.cboProvince);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Location = new System.Drawing.Point(20, 278);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(724, 226);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Coordonnées";
            // 
            // txtCourriel
            // 
            this.txtCourriel.Location = new System.Drawing.Point(279, 193);
            this.txtCourriel.MaxLength = 254;
            this.txtCourriel.Name = "txtCourriel";
            this.txtCourriel.Size = new System.Drawing.Size(347, 22);
            this.txtCourriel.TabIndex = 12;
            // 
            // txtRue
            // 
            this.txtRue.Location = new System.Drawing.Point(454, 57);
            this.txtRue.MaxLength = 20;
            this.txtRue.Name = "txtRue";
            this.txtRue.Size = new System.Drawing.Size(198, 22);
            this.txtRue.TabIndex = 7;
            // 
            // mtxtCodePostal
            // 
            this.mtxtCodePostal.Location = new System.Drawing.Point(278, 120);
            this.mtxtCodePostal.Mask = ">L0L 0L0";
            this.mtxtCodePostal.Name = "mtxtCodePostal";
            this.mtxtCodePostal.Size = new System.Drawing.Size(65, 22);
            this.mtxtCodePostal.TabIndex = 9;
            // 
            // txtVille
            // 
            this.txtVille.Location = new System.Drawing.Point(148, 54);
            this.txtVille.MaxLength = 30;
            this.txtVille.Name = "txtVille";
            this.txtVille.Size = new System.Drawing.Size(257, 22);
            this.txtVille.TabIndex = 6;
            // 
            // mtxtCellulaire
            // 
            this.mtxtCellulaire.Location = new System.Drawing.Point(26, 193);
            this.mtxtCellulaire.Mask = "(999) 000-0000";
            this.mtxtCellulaire.Name = "mtxtCellulaire";
            this.mtxtCellulaire.Size = new System.Drawing.Size(106, 22);
            this.mtxtCellulaire.TabIndex = 11;
            // 
            // nudNoCivique
            // 
            this.nudNoCivique.Location = new System.Drawing.Point(24, 60);
            this.nudNoCivique.Maximum = new decimal(new int[] {
            30000,
            0,
            0,
            0});
            this.nudNoCivique.Name = "nudNoCivique";
            this.nudNoCivique.Size = new System.Drawing.Size(82, 22);
            this.nudNoCivique.TabIndex = 5;
            // 
            // mtxtTelephone
            // 
            this.mtxtTelephone.Location = new System.Drawing.Point(453, 117);
            this.mtxtTelephone.Mask = "(999) 000-0000";
            this.mtxtTelephone.Name = "mtxtTelephone";
            this.mtxtTelephone.Size = new System.Drawing.Size(109, 22);
            this.mtxtTelephone.TabIndex = 10;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(275, 174);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(53, 16);
            this.label13.TabIndex = 15;
            this.label13.Text = "Courriel";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(275, 98);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(81, 16);
            this.label12.TabIndex = 14;
            this.label12.Text = "Code Postal";
            // 
            // cboProvince
            // 
            this.cboProvince.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProvince.FormattingEnabled = true;
            this.cboProvince.Location = new System.Drawing.Point(24, 117);
            this.cboProvince.Name = "cboProvince";
            this.cboProvince.Size = new System.Drawing.Size(163, 24);
            this.cboProvince.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(21, 98);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(60, 16);
            this.label11.TabIndex = 13;
            this.label11.Text = "Province";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(451, 38);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(33, 16);
            this.label10.TabIndex = 12;
            this.label10.Text = "Ville";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(145, 38);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(32, 16);
            this.label9.TabIndex = 11;
            this.label9.Text = "Rue";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(451, 98);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(73, 16);
            this.label8.TabIndex = 10;
            this.label8.Text = "Téléphone";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(21, 174);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 16);
            this.label7.TabIndex = 9;
            this.label7.Text = "Cellulaire";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(21, 38);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 16);
            this.label6.TabIndex = 8;
            this.label6.Text = "No Civique";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtRemarque);
            this.groupBox3.Controls.Add(this.txtMotDePasse);
            this.groupBox3.Controls.Add(this.checkRemarque);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.nudSalaire);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.cboTypeEmploye);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Location = new System.Drawing.Point(20, 530);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(724, 244);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Emploi";
            // 
            // txtRemarque
            // 
            this.txtRemarque.Enabled = false;
            this.txtRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemarque.Location = new System.Drawing.Point(31, 177);
            this.txtRemarque.Margin = new System.Windows.Forms.Padding(2);
            this.txtRemarque.MaxLength = 100;
            this.txtRemarque.Multiline = true;
            this.txtRemarque.Name = "txtRemarque";
            this.txtRemarque.Size = new System.Drawing.Size(473, 59);
            this.txtRemarque.TabIndex = 17;
            // 
            // txtMotDePasse
            // 
            this.txtMotDePasse.Location = new System.Drawing.Point(24, 112);
            this.txtMotDePasse.MaxLength = 255;
            this.txtMotDePasse.Name = "txtMotDePasse";
            this.txtMotDePasse.Size = new System.Drawing.Size(347, 22);
            this.txtMotDePasse.TabIndex = 15;
            // 
            // checkRemarque
            // 
            this.checkRemarque.AutoSize = true;
            this.checkRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkRemarque.Location = new System.Drawing.Point(21, 152);
            this.checkRemarque.Margin = new System.Windows.Forms.Padding(2);
            this.checkRemarque.Name = "checkRemarque";
            this.checkRemarque.Size = new System.Drawing.Size(187, 24);
            this.checkRemarque.TabIndex = 16;
            this.checkRemarque.Text = "Ajouter une remarque ?";
            this.checkRemarque.UseVisualStyleBackColor = true;
            this.checkRemarque.CheckedChanged += new System.EventHandler(this.checkRemarque_CheckedChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(21, 93);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(89, 16);
            this.label16.TabIndex = 75;
            this.label16.Text = "Mot de passe";
            // 
            // nudSalaire
            // 
            this.nudSalaire.DecimalPlaces = 2;
            this.nudSalaire.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nudSalaire.Location = new System.Drawing.Point(328, 52);
            this.nudSalaire.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudSalaire.Minimum = new decimal(new int[] {
            17,
            0,
            0,
            0});
            this.nudSalaire.Name = "nudSalaire";
            this.nudSalaire.Size = new System.Drawing.Size(82, 22);
            this.nudSalaire.TabIndex = 14;
            this.nudSalaire.Value = new decimal(new int[] {
            17,
            0,
            0,
            0});
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(325, 33);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(95, 16);
            this.label15.TabIndex = 74;
            this.label15.Text = "Salaire horaire";
            // 
            // cboTypeEmploye
            // 
            this.cboTypeEmploye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTypeEmploye.FormattingEnabled = true;
            this.cboTypeEmploye.Location = new System.Drawing.Point(21, 52);
            this.cboTypeEmploye.Name = "cboTypeEmploye";
            this.cboTypeEmploye.Size = new System.Drawing.Size(265, 24);
            this.cboTypeEmploye.TabIndex = 13;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(17, 33);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(106, 16);
            this.label14.TabIndex = 74;
            this.label14.Text = "Type d\'employé";
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.BackColor = System.Drawing.Color.Red;
            this.btnAnnuler.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnuler.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAnnuler.Location = new System.Drawing.Point(541, 791);
            this.btnAnnuler.Margin = new System.Windows.Forms.Padding(2);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(208, 38);
            this.btnAnnuler.TabIndex = 19;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = false;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(77)))), ((int)(((byte)(35)))));
            this.btnEnregistrer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnregistrer.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEnregistrer.Location = new System.Drawing.Point(316, 791);
            this.btnEnregistrer.Margin = new System.Windows.Forms.Padding(2);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(208, 38);
            this.btnEnregistrer.TabIndex = 18;
            this.btnEnregistrer.Text = "Inscrire cet abonnement";
            this.btnEnregistrer.UseVisualStyleBackColor = false;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // frmFicheEmploye
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 840);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnEnregistrer);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.grpIdentite);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmFicheEmploye";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmFicheEmploye";
            this.Load += new System.EventHandler(this.frmFicheEmploye_Load);
            this.grpIdentite.ResumeLayout(false);
            this.grpIdentite.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNoCivique)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSalaire)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpIdentite;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.TextBox txtNoEmp;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpNaissanceEmp;
        private System.Windows.Forms.ComboBox cboSexe;
        private System.Windows.Forms.MaskedTextBox mtxtCellulaire;
        private System.Windows.Forms.NumericUpDown nudNoCivique;
        private System.Windows.Forms.ComboBox cboProvince;
        private System.Windows.Forms.MaskedTextBox mtxtCodePostal;
        private System.Windows.Forms.TextBox txtRue;
        private System.Windows.Forms.TextBox txtVille;
        private System.Windows.Forms.MaskedTextBox mtxtTelephone;
        private System.Windows.Forms.TextBox txtRemarque;
        private System.Windows.Forms.CheckBox checkRemarque;
        private System.Windows.Forms.TextBox txtCourriel;
        private System.Windows.Forms.NumericUpDown nudSalaire;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cboTypeEmploye;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtMotDePasse;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnEnregistrer;
    }
}