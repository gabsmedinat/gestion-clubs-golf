namespace clubs_golfs
{
    partial class frmPartieDeGolfJouee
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
            this.dgvAbonnements = new System.Windows.Forms.DataGridView();
            this.cbFiltres = new System.Windows.Forms.ComboBox();
            this.cbTerrains = new System.Windows.Forms.ComboBox();
            this.tbPointage = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.checkRemarque = new System.Windows.Forms.CheckBox();
            this.tbRemarque = new System.Windows.Forms.TextBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.imageTerrain = new System.Windows.Forms.Panel();
            this.btnAjouterPartieJouee = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonnements)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAbonnements
            // 
            this.dgvAbonnements.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAbonnements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAbonnements.Location = new System.Drawing.Point(21, 116);
            this.dgvAbonnements.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvAbonnements.MultiSelect = false;
            this.dgvAbonnements.Name = "dgvAbonnements";
            this.dgvAbonnements.RowHeadersVisible = false;
            this.dgvAbonnements.RowHeadersWidth = 40;
            this.dgvAbonnements.RowTemplate.Height = 15;
            this.dgvAbonnements.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dgvAbonnements.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAbonnements.Size = new System.Drawing.Size(432, 190);
            this.dgvAbonnements.TabIndex = 0;
            // 
            // cbFiltres
            // 
            this.cbFiltres.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFiltres.FormattingEnabled = true;
            this.cbFiltres.Location = new System.Drawing.Point(24, 62);
            this.cbFiltres.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbFiltres.Name = "cbFiltres";
            this.cbFiltres.Size = new System.Drawing.Size(187, 21);
            this.cbFiltres.TabIndex = 1;
            this.cbFiltres.SelectedValueChanged += new System.EventHandler(this.cbFiltres_SelectedValueChanged);
            // 
            // cbTerrains
            // 
            this.cbTerrains.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTerrains.FormattingEnabled = true;
            this.cbTerrains.Location = new System.Drawing.Point(442, 62);
            this.cbTerrains.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbTerrains.Name = "cbTerrains";
            this.cbTerrains.Size = new System.Drawing.Size(187, 21);
            this.cbTerrains.TabIndex = 2;
            this.cbTerrains.SelectedValueChanged += new System.EventHandler(this.choisirTerrain);
            // 
            // tbPointage
            // 
            this.tbPointage.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbPointage.Location = new System.Drawing.Point(24, 353);
            this.tbPointage.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbPointage.Name = "tbPointage";
            this.tbPointage.Size = new System.Drawing.Size(187, 23);
            this.tbPointage.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 331);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "Pointage";
            // 
            // checkRemarque
            // 
            this.checkRemarque.AutoSize = true;
            this.checkRemarque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkRemarque.Location = new System.Drawing.Point(282, 329);
            this.checkRemarque.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.checkRemarque.Name = "checkRemarque";
            this.checkRemarque.Size = new System.Drawing.Size(150, 19);
            this.checkRemarque.TabIndex = 5;
            this.checkRemarque.Text = "Ajouter une remarque ?";
            this.checkRemarque.UseVisualStyleBackColor = true;
            this.checkRemarque.CheckedChanged += new System.EventHandler(this.checkRemarque_CheckedChanged);
            // 
            // tbRemarque
            // 
            this.tbRemarque.Location = new System.Drawing.Point(282, 362);
            this.tbRemarque.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbRemarque.Multiline = true;
            this.tbRemarque.Name = "tbRemarque";
            this.tbRemarque.Size = new System.Drawing.Size(394, 85);
            this.tbRemarque.TabIndex = 6;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imageTerrain
            // 
            this.imageTerrain.BackColor = System.Drawing.Color.Transparent;
            this.imageTerrain.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.imageTerrain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imageTerrain.Location = new System.Drawing.Point(454, 116);
            this.imageTerrain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.imageTerrain.Name = "imageTerrain";
            this.imageTerrain.Size = new System.Drawing.Size(222, 191);
            this.imageTerrain.TabIndex = 7;
            // 
            // btnAjouterPartieJouee
            // 
            this.btnAjouterPartieJouee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(77)))), ((int)(((byte)(35)))));
            this.btnAjouterPartieJouee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAjouterPartieJouee.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAjouterPartieJouee.Location = new System.Drawing.Point(24, 396);
            this.btnAjouterPartieJouee.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAjouterPartieJouee.Name = "btnAjouterPartieJouee";
            this.btnAjouterPartieJouee.Size = new System.Drawing.Size(156, 50);
            this.btnAjouterPartieJouee.TabIndex = 8;
            this.btnAjouterPartieJouee.Text = "Ajouter partie jouée";
            this.btnAjouterPartieJouee.UseVisualStyleBackColor = false;
            this.btnAjouterPartieJouee.Click += new System.EventHandler(this.btnAjouterPartieJouee_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(140)))), ((int)(((byte)(50)))));
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(699, 34);
            this.panel1.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(12, 5);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(224, 19);
            this.label4.TabIndex = 21;
            this.label4.Text = "Ajouter une partie de golf jouée";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.Dock = System.Windows.Forms.DockStyle.Right;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(667, 0);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(32, 34);
            this.button1.TabIndex = 10;
            this.button1.TabStop = false;
            this.button1.Text = "🗙";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // frmPartieDeGolfJouee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(699, 476);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnAjouterPartieJouee);
            this.Controls.Add(this.imageTerrain);
            this.Controls.Add(this.tbRemarque);
            this.Controls.Add(this.checkRemarque);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbPointage);
            this.Controls.Add(this.cbTerrains);
            this.Controls.Add(this.cbFiltres);
            this.Controls.Add(this.dgvAbonnements);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "frmPartieDeGolfJouee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inscription d\'une partie de golf jouée (par Gabriel)";
            this.Load += new System.EventHandler(this.frmPartieDeGolfJouee_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAbonnements)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAbonnements;
        private System.Windows.Forms.ComboBox cbFiltres;
        private System.Windows.Forms.ComboBox cbTerrains;
        private System.Windows.Forms.TextBox tbPointage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkRemarque;
        private System.Windows.Forms.TextBox tbRemarque;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Panel imageTerrain;
        private System.Windows.Forms.Button btnAjouterPartieJouee;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label4;
    }
}