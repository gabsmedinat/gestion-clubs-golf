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
    public partial class frmRapportPartiesParAnnee : Form
    {
        DataClasses1DataContext db = new DataClasses1DataContext();
        public frmRapportPartiesParAnnee()
        {
            InitializeComponent();
        }


        public List<int> ChargerAnnee()
        {
            return db.PartiesJouees
                     .Select(p => p.DatePartie.Year)
                     .Distinct()
                     .OrderBy(a => a)
                     .ToList();
        }

        private void frmRapportPartiesParAnnee_Load(object sender, EventArgs e)
        {
            StartPosition = FormStartPosition.CenterScreen;

            cboAnnee.DataSource = ChargerAnnee();

            cboAnnee.SelectedIndex = cboAnnee.Items.Count - 1;

            int annee = (int)cboAnnee.SelectedItem;
            dgParties.RowHeadersVisible = false;

            dgParties.DataSource = ChargerParties(annee);

            lblTotalParties.Text = "Total de parties: " + ChargerNbParties(annee).ToString();

            lblTotalTrous.Text = "Total de trous: " + ChargerNbTroues(annee).ToString();

        }

        public class PartieAffichage
        {
            public DateTime DatePartie { get; set; }
            public string IDAbonne { get; set; }
            public string NomComplet { get; set; }
            public string Terrain { get; set; }
            public int NombreTrous { get; set; }
            public int Pointage { get; set; }
            public string Remarque { get; set; }
        }

        public List<PartieAffichage> ChargerParties(int annee)
        {
            return (from p in db.PartiesJouees
                    join a in db.Abonnements
                        on p.IdAbonnement equals a.Id
                    join t in db.Terrains
                        on p.NoTerrain equals t.No
                    where p.DatePartie.Year == annee
                    select new PartieAffichage
                    {
                        DatePartie = p.DatePartie,
                        IDAbonne = a.Id,
                        NomComplet = a.Nom + " " + a.Prenom,
                        Terrain = t.Nom,
                        NombreTrous = (int)t.NombreTrous,
                        Pointage = p.Pointage,
                        Remarque = p.Remarque
                    }).ToList();
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            if (cboAnnee.SelectedItem != null)
            {
                int annee = (int)cboAnnee.SelectedItem;

                dgParties.DataSource = ChargerParties(annee);
                lblTotalParties.Text = "Total de parties: " + ChargerNbParties(annee).ToString();

                lblTotalTrous.Text = "Total de trous: " + ChargerNbTroues(annee).ToString();
            }
        }

        public int ChargerNbParties(int annee)
        {
            return db.PartiesJouees
                     .Count(p => p.DatePartie.Year == annee);
        }

        public int ChargerNbTroues(int annee)
        {
            return (int)(from p in db.PartiesJouees
                    join t in db.Terrains
                        on p.NoTerrain equals t.No
                    where p.DatePartie.Year == annee
                    select t.NombreTrous).Sum();
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
