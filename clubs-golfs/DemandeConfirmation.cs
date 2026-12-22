using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class DemandeConfirmation : Form
    {
        string texte = "";
        bool reponse;
        public DemandeConfirmation(string texteMessage)
        {
            InitializeComponent();
            this.texte = texteMessage;
            this.reponse = false;

            lblMessage.Text = this.texte;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAffirmation_Click(object sender, EventArgs e)
        {
            this.reponse = true;
            this.Hide();
        }

        private void btnNegation_Click(object sender, EventArgs e)
        {
            this.reponse = false;
            this.Hide();
        }

        public bool getReponse()
        {
            return this.reponse;
        }
    }
}
