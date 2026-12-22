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
    public partial class frmLstRapports : Form
    {
        public frmLstRapports()
        {
            InitializeComponent();
        }

        private void btnRapportDepParAbo_Click(object sender, EventArgs e)
        {
            frmRapportDepensesParAbonnement frmRapportDepensesParAbonnement = new frmRapportDepensesParAbonnement();
            this.Hide();
            frmRapportDepensesParAbonnement.ShowDialog();
            this.Show();
        }

        private void btnDepParAn_Click(object sender, EventArgs e)
        {
            frmRapportDepensesParAnnee frmRapportDepensesParAnnee = new frmRapportDepensesParAnnee();
            this.Hide();
            frmRapportDepensesParAnnee.ShowDialog();
            this.Show();
        }

        private void btnDepParEmp_Click(object sender, EventArgs e)
        {
            frmRapportDepensesParEmploye frmRapportDepensesParEmploye = new frmRapportDepensesParEmploye();
            this.Hide();
            frmRapportDepensesParEmploye.ShowDialog();
            this.Show();
        }

        private void btnPartieParAbo_Click(object sender, EventArgs e)
        {
            frmRapportPartiesAbonnement frmRapportPartiesParAbonnement = new frmRapportPartiesAbonnement();
            this.Hide();
            frmRapportPartiesParAbonnement.ShowDialog();
            this.Show();
        }

        private void btnPartiesParTer_Click(object sender, EventArgs e)
        {
            frmRapportPartiesJoueesParTerrain frmRapportPartiesJoueesParTerrain = new frmRapportPartiesJoueesParTerrain();
            this.Hide();
            frmRapportPartiesJoueesParTerrain.ShowDialog();
            this.Show();
        }

        private void btnPartieParAn_Click(object sender, EventArgs e)
        {
            frmRapportPartiesParAnnee frmRapportPartiesParAnnee = new frmRapportPartiesParAnnee();
            this.Hide();
            frmRapportPartiesParAnnee.ShowDialog();
            this.Show();
        }
    }
}
