namespace clubs_golfs
{
    partial class frmInscriptionDepense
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.cbAbonnePrincipal = new System.Windows.Forms.ComboBox();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.cbTypeService = new System.Windows.Forms.ComboBox();
            this.checkRemarque = new System.Windows.Forms.CheckBox();
            this.inputMontant = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnInscrireDepense = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inputMontant)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(140)))), ((int)(((byte)(50)))));
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(862, 66);
            this.panel1.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(22, 19);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(280, 37);
            this.label4.TabIndex = 20;
            this.label4.Text = "Inscrire une dépense";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.Dock = System.Windows.Forms.DockStyle.Right;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(798, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(64, 66);
            this.button1.TabIndex = 10;
            this.button1.TabStop = false;
            this.button1.Text = "🗙";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cbAbonnePrincipal
            // 
            this.cbAbonnePrincipal.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAbonnePrincipal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbAbonnePrincipal.FormattingEnabled = true;
            this.cbAbonnePrincipal.Location = new System.Drawing.Point(42, 134);
            this.cbAbonnePrincipal.Name = "cbAbonnePrincipal";
            this.cbAbonnePrincipal.Size = new System.Drawing.Size(485, 40);
            this.cbAbonnePrincipal.TabIndex = 0;
            // 
            // tbRemarque
            // 
            this.tbRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbRemarque.Location = new System.Drawing.Point(42, 514);
            this.tbRemarque.Multiline = true;
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.Size = new System.Drawing.Size(776, 120);
            this.tbRemarque.TabIndex = 3;
            // 
            // cbTypeService
            // 
            this.cbTypeService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTypeService.Enabled = false;
            this.cbTypeService.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbTypeService.FormattingEnabled = true;
            this.cbTypeService.Location = new System.Drawing.Point(42, 259);
            this.cbTypeService.Name = "cbTypeService";
            this.cbTypeService.Size = new System.Drawing.Size(344, 40);
            this.cbTypeService.TabIndex = 1;
            // 
            // checkRemarque
            // 
            this.checkRemarque.AutoSize = true;
            this.checkRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkRemarque.Location = new System.Drawing.Point(42, 447);
            this.checkRemarque.Name = "checkRemarque";
            this.checkRemarque.Size = new System.Drawing.Size(300, 36);
            this.checkRemarque.TabIndex = 14;
            this.checkRemarque.Text = "Ajouter une remarque ?";
            this.checkRemarque.UseVisualStyleBackColor = true;
            this.checkRemarque.CheckedChanged += new System.EventHandler(this.checkRemarque_CheckedChanged);
            // 
            // inputMontant
            // 
            this.inputMontant.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.inputMontant.DecimalPlaces = 2;
            this.inputMontant.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inputMontant.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.inputMontant.Location = new System.Drawing.Point(42, 362);
            this.inputMontant.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.inputMontant.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.inputMontant.Name = "inputMontant";
            this.inputMontant.Size = new System.Drawing.Size(140, 35);
            this.inputMontant.TabIndex = 2;
            this.inputMontant.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(182, 362);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 32);
            this.label1.TabIndex = 16;
            this.label1.Text = "Montant dépense";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(36, 220);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(179, 32);
            this.label2.TabIndex = 17;
            this.label2.Text = "Type de service";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(36, 100);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 32);
            this.label3.TabIndex = 18;
            this.label3.Text = "Client";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnInscrireDepense
            // 
            this.btnInscrireDepense.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(77)))), ((int)(((byte)(35)))));
            this.btnInscrireDepense.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInscrireDepense.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnInscrireDepense.Location = new System.Drawing.Point(42, 680);
            this.btnInscrireDepense.Name = "btnInscrireDepense";
            this.btnInscrireDepense.Size = new System.Drawing.Size(312, 95);
            this.btnInscrireDepense.TabIndex = 4;
            this.btnInscrireDepense.Text = "Inscrire cette dépense";
            this.btnInscrireDepense.UseVisualStyleBackColor = false;
            this.btnInscrireDepense.Click += new System.EventHandler(this.btnInscrireDepense_Click);
            // 
            // frmInscriptionDepense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(862, 819);
            this.Controls.Add(this.btnInscrireDepense);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.inputMontant);
            this.Controls.Add(this.checkRemarque);
            this.Controls.Add(this.cbTypeService);
            this.Controls.Add(this.tbRemarque);
            this.Controls.Add(this.cbAbonnePrincipal);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmInscriptionDepense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmInscriptionDepense";
            this.Load += new System.EventHandler(this.frmInscriptionDepense_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inputMontant)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cbAbonnePrincipal;
        private System.Windows.Forms.TextBox tbRemarque;
        private System.Windows.Forms.ComboBox cbTypeService;
        private System.Windows.Forms.CheckBox checkRemarque;
        private System.Windows.Forms.NumericUpDown inputMontant;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnInscrireDepense;
        private System.Windows.Forms.Label label4;
    }
}