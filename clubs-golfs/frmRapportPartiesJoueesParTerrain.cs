using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmRapportPartiesJoueesParTerrain : Form
    {
        private class ItemTerrain
        {
            public int No { get; set; }
            public string Affichage { get; set; }
        }

        private class LignePartieTerrain
        {
            public string DatePartie { get; set; }
            public string IdAbonnement { get; set; }
            public string NomComplet { get; set; }
            public int Pointage { get; set; }
            public string Remarque { get; set; }
        }

        public frmRapportPartiesJoueesParTerrain()
        {
            InitializeComponent();
        }

        private void frmRapportPartiesJoueesParTerrain_Load(object sender, EventArgs e)
        {
            ConfigurerGrille();
            RemplirTerrains();
            ChargerRapport();
        }

        private void ConfigurerGrille()
        {
            dgPartiesParTerrain.ReadOnly = true;
            dgPartiesParTerrain.AllowUserToAddRows = false;
            dgPartiesParTerrain.AllowUserToDeleteRows = false;
            dgPartiesParTerrain.MultiSelect = false;
            dgPartiesParTerrain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgPartiesParTerrain.AutoGenerateColumns = false;
            dgPartiesParTerrain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgPartiesParTerrain.RowHeadersVisible = false;

            if (dgPartiesParTerrain.Columns.Count == 0)
            {
                dgPartiesParTerrain.Columns.Add("colDatePartie", "Date de la partie");
                dgPartiesParTerrain.Columns.Add("colAbonnement", "Abonnement");
                dgPartiesParTerrain.Columns.Add("colNomComplet", "Nom complet");
                dgPartiesParTerrain.Columns.Add("colPointage", "Pointage");
                dgPartiesParTerrain.Columns.Add("colRemarque", "Remarque");
            }
        }

        private void RemplirTerrains()
        {
            using (var ctx = new DataClasses1DataContext())
            {
                var terrains = (from t in ctx.Terrains
                                orderby t.Nom, t.No
                                select new ItemTerrain
                                {
                                    No = t.No,
                                    Affichage = t.Nom + " (" + (t.NombreTrous ?? 0) + " trous)"
                                }).ToList();

                cboTerrain.DisplayMember = "Affichage";
                cboTerrain.ValueMember = "No";
                cboTerrain.DataSource = terrains;
            }
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            ChargerRapport();
        }

        private void ChargerRapport()
        {
            var terrainSelectionne = cboTerrain.SelectedItem as ItemTerrain;
            if (terrainSelectionne == null)
            {
                return;
            }

            using (var ctx = new DataClasses1DataContext())
            {
                var donneesBrutes = (from p in ctx.PartiesJouees
                                     join t in ctx.Terrains on p.NoTerrain equals t.No
                                     join a in ctx.Abonnements on p.IdAbonnement equals a.Id
                                     where p.NoTerrain == terrainSelectionne.No
                                     orderby p.DatePartie descending, a.Nom, a.Prenom
                                     select new
                                     {
                                         p.DatePartie,
                                         Terrain = t.Nom,
                                         IdAbonnement = p.IdAbonnement,
                                         NomComplet = a.Nom + ", " + a.Prenom,
                                         p.Pointage,
                                         Remarque = p.Remarque ?? string.Empty
                                     }).ToList();

                var lignes = donneesBrutes.Select(x => new LignePartieTerrain
                {
                    DatePartie = x.DatePartie.ToString("yyyy-MM-dd"),
                    IdAbonnement = (x.IdAbonnement ?? string.Empty).Trim(),
                    NomComplet = x.NomComplet,
                    Pointage = x.Pointage,
                    Remarque = x.Remarque
                }).ToList();

                int totalParties = lignes.Count;
                int totalPoints = lignes.Sum(x => x.Pointage);
                double moyennePoints = totalParties > 0 ? lignes.Average(x => x.Pointage) : 0.0;

                lblTotalParties.Text = "Nombre de parties jouées : : " + totalParties;
                lblTotalPointage.Text = "Total des points : " + totalPoints;
                lblPointageMoyen.Text = "Pointage moyen : " + moyennePoints.ToString("F1");

                RemplirGrille(lignes);
            }
        }

        private void RemplirGrille(List<LignePartieTerrain> lignes)
        {
            ConfigurerGrille();

            dgPartiesParTerrain.SuspendLayout();
            dgPartiesParTerrain.Rows.Clear();

            foreach (var ligne in lignes)
            {
                dgPartiesParTerrain.Rows.Add(
                    ligne.DatePartie,
                    ligne.IdAbonnement,
                    ligne.NomComplet,
                    ligne.Pointage,
                    ligne.Remarque
                );
            }

            dgPartiesParTerrain.ResumeLayout();
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}