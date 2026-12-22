namespace clubs_golfs
{
    partial class frmAuthentification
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAuthentification));
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBoxMDPasse = new System.Windows.Forms.TextBox();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.errMessage = new System.Windows.Forms.ErrorProvider(this.components);
            this.nupEmploye = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.errMessage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupEmploye)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.label2.Location = new System.Drawing.Point(55, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 33);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mot de passe:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.label1.Location = new System.Drawing.Point(55, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 33);
            this.label1.TabIndex = 2;
            this.label1.Text = "Numéro d\'employé:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtBoxMDPasse
            // 
            this.txtBoxMDPasse.Location = new System.Drawing.Point(244, 129);
            this.txtBoxMDPasse.Name = "txtBoxMDPasse";
            this.txtBoxMDPasse.Size = new System.Drawing.Size(250, 22);
            this.txtBoxMDPasse.TabIndex = 1;
            this.txtBoxMDPasse.UseSystemPasswordChar = true;
            this.txtBoxMDPasse.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmAuthentification_KeyDown);
            // 
            // btnConnexion
            // 
            this.btnConnexion.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.btnConnexion.Location = new System.Drawing.Point(206, 188);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(134, 39);
            this.btnConnexion.TabIndex = 3;
            this.btnConnexion.Text = "Connexion";
            this.btnConnexion.UseVisualStyleBackColor = true;
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click);
            // 
            // errMessage
            // 
            this.errMessage.ContainerControl = this;
            // 
            // nupEmploye
            // 
            this.nupEmploye.Location = new System.Drawing.Point(244, 52);
            this.nupEmploye.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nupEmploye.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupEmploye.Name = "nupEmploye";
            this.nupEmploye.Size = new System.Drawing.Size(250, 22);
            this.nupEmploye.TabIndex = 0;
            this.nupEmploye.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // frmAuthentification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 267);
            this.Controls.Add(this.nupEmploye);
            this.Controls.Add(this.btnConnexion);
            this.Controls.Add(this.txtBoxMDPasse);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmAuthentification";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Authentification - gestion de clubs de golf";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmAuthentification_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.errMessage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupEmploye)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBoxMDPasse;
        private System.Windows.Forms.Button btnConnexion;
        private System.Windows.Forms.ErrorProvider errMessage;
        private System.Windows.Forms.NumericUpDown nupEmploye;
    }
}