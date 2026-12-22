using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmRapportPartiesAbonnement : Form
    {
        private class LigneRapportPartie
        {
            public string DatePartie { get; set; }
            public string Terrain { get; set; }
            public int NombreTrous { get; set; }
            public int Pointage { get; set; }
            public string Remarque { get; set; }
        }

        public frmRapportPartiesAbonnement()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            Load += frmRapportPartiesAbonnement_Load;
            btnRechercher.Click += btnRechercher_Click;
            txtRecherche.KeyDown += txtRecherche_KeyDown;
            cboAbonnement.SelectedIndexChanged += cboAbonnement_SelectedIndexChanged;
            btnFermer.Click += btnFermer_Click;
        }

        private void frmRapportPartiesAbonnement_Load(object sender, EventArgs e)
        {
            ConfigurerGrilleParties();
            ChargerListeAbonnements();
        }

        private void ConfigurerGrilleParties()
        {
            dgParties.ReadOnly = true;
            dgParties.AllowUserToAddRows = false;
            dgParties.AllowUserToDeleteRows = false;
            dgParties.MultiSelect = false;
            dgParties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgParties.AutoGenerateColumns = false;
            dgParties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgParties.RowHeadersVisible = false;

            if (dgParties.Columns.Count == 0)
            {
                dgParties.Columns.Add("colDatePartie", "Date de la partie");
                dgParties.Columns.Add("colTerrain", "Terrain");
                dgParties.Columns.Add("colTrous", "Nombre de trous");
                dgParties.Columns.Add("colPointage", "Pointage");
                dgParties.Columns.Add("colRemarque", "Remarque");
            }
        }

        private string ObtenirIdSelectionne()
        {
            return (cboAbonnement.SelectedItem as ItemAbonnement)?.Id?.Trim() ?? string.Empty;
        }

        private void ChargerListeAbonnements(string filtre = "")
        {
            var resultats = AbonnementHelper.RechercherAbonnements(filtre);

            cboAbonnement.SelectedIndexChanged -= cboAbonnement_SelectedIndexChanged;
            cboAbonnement.DataSource = null;
            cboAbonnement.DisplayMember = "Affichage";
            cboAbonnement.ValueMember = "Id";
            cboAbonnement.DataSource = resultats;
            cboAbonnement.SelectedIndexChanged += cboAbonnement_SelectedIndexChanged;

            if (resultats.Count > 0)
            {
                cboAbonnement.SelectedIndex = 0;
                MettreAJourRapport(resultats[0].Id.Trim());
            }
            else
            {
                ViderRapport();
            }
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            ChargerListeAbonnements(txtRecherche.Text.Trim());
        }

        private void txtRecherche_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                ChargerListeAbonnements(txtRecherche.Text.Trim());
            }
        }

        private void cboAbonnement_SelectedIndexChanged(object sender, EventArgs e)
        {
            string id = ObtenirIdSelectionne();
            if (string.IsNullOrWhiteSpace(id))
            {
                ViderRapport();
                return;
            }

            MettreAJourRapport(id);
        }

        private void MettreAJourRapport(string idAbonnement)
        {
            using (var ctx = new DataClasses1DataContext())
            {
                var abonne = (from a in ctx.Abonnements
                              join t in ctx.TypesAbonnement on a.NoTypeAbonnement equals t.No
                              where a.Id.Trim() == idAbonnement
                              select new
                              {
                                  a.Id,
                                  a.Nom,
                                  a.Prenom,
                                  a.DateAbonnement,
                                  TypeDesc = "#" + t.No + " - " + t.Description,
                                  DernierReab = (from r in ctx.Reabonnements
                                                 where r.IdAbonnement.Trim() == a.Id.Trim()
                                                 orderby r.DateRenouvellement descending
                                                 select (DateTime?)r.DateRenouvellement).FirstOrDefault()
                              }).FirstOrDefault();

                if (abonne == null)
                {
                    ViderRapport();
                    return;
                }

                DateTime dateRef = (abonne.DernierReab.HasValue && abonne.DernierReab.Value.Date > abonne.DateAbonnement.Date)
                    ? abonne.DernierReab.Value.Date
                    : abonne.DateAbonnement.Date;

                txtIdAbonnement.Text = abonne.Id;
                txtNomComplet.Text = abonne.Prenom + " " + abonne.Nom;
                txtTypeAbonnement.Text = abonne.TypeDesc;
                txtDateAbonnement.Text = abonne.DateAbonnement.ToString("yyyy-MM-dd");
                txtDernierReabonnement.Text = abonne.DernierReab.HasValue
                    ? abonne.DernierReab.Value.ToString("yyyy-MM-dd")
                    : "Aucun";
                txtStatut.Text = DateTime.Today < dateRef.AddYears(1) ? "Actif" : "À renouveler";

                var donneesBrutes = (from p in ctx.PartiesJouees
                                     join t in ctx.Terrains on p.NoTerrain equals t.No
                                     where p.IdAbonnement.Trim() == idAbonnement
                                     orderby p.DatePartie descending, t.Nom
                                     select new
                                     {
                                         p.DatePartie,
                                         Terrain = t.Nom,
                                         NombreTrous = t.NombreTrous ?? 0,
                                         p.Pointage,
                                         p.Remarque
                                     }).ToList();

                var lignes = donneesBrutes.Select(x => new LigneRapportPartie
                {
                    DatePartie = x.DatePartie.ToString("yyyy-MM-dd"),
                    Terrain = x.Terrain,
                    NombreTrous = x.NombreTrous,
                    Pointage = x.Pointage,
                    Remarque = x.Remarque ?? string.Empty
                }).ToList();

                RemplirGrilleParties(lignes);
                MettreAJourTotaux(lignes);
            }
        }

        private void RemplirGrilleParties(List<LigneRapportPartie> lignes)
        {
            if (dgParties.Columns.Count == 0)
                return;

            dgParties.SuspendLayout();
            dgParties.Rows.Clear();

            foreach (var ligne in lignes)
            {
                dgParties.Rows.Add(
                    ligne.DatePartie,
                    ligne.Terrain,
                    ligne.NombreTrous + " trous",
                    ligne.Pointage,
                    ligne.Remarque
                );
            }

            dgParties.ResumeLayout();
        }

        private void MettreAJourTotaux(List<LigneRapportPartie> lignes)
        {
            lblTotalParties.Text = "Total des parties : " + lignes.Count;
            lblTotalTrous.Text = "Total des trous joués : " + lignes.Sum(x => x.NombreTrous);
        }

        private void ViderRapport()
        {
            txtIdAbonnement.Text = string.Empty;
            txtNomComplet.Text = string.Empty;
            txtTypeAbonnement.Text = string.Empty;
            txtDateAbonnement.Text = string.Empty;
            txtDernierReabonnement.Text = string.Empty;
            txtStatut.Text = string.Empty;

            RemplirGrilleParties(new List<LigneRapportPartie>());
            MettreAJourTotaux(new List<LigneRapportPartie>());
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}