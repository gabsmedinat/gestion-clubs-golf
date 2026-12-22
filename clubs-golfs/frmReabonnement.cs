using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmReabonnement : Form
    {
        private DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        private List<ItemAbonnement> _tousLesAbonnements = new List<ItemAbonnement>(); // Liste complète des abonnements chargés

        private class ItemAbonnement
        {
            public string Id { get; set; }
            public string NomComplet { get; set; }
            public string Affichage { get; set; }
        }

        // Initialise le formulaire
        public frmReabonnement()
        {
            InitializeComponent();
        }

        // Configure les contrôles et charge les données à l'ouverture
        private void frmReabonnement_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;

            // Masque la remarque par défaut
            tbRemarque.MaxLength = 100;
            tbRemarque.Visible = false;
            tbRemarque.Text = string.Empty;
            checkRemarque.Checked = false;

            // Initialise la date du jour et désactive l'enregistrement tant qu'aucun abonnement n'est prêt
            dtpDateRenouvellement.Value = DateTime.Today;
            btnEnregistrerReabonnement.Enabled = false;

            ConfigurerGrilleDependants();
            ChargerListeAbonnements();
        }

        // Configure la grille des dépendants en lecture seule
        private void ConfigurerGrilleDependants()
        {
            dgDependants.ReadOnly = true;
            dgDependants.AllowUserToAddRows = false;
            dgDependants.AllowUserToDeleteRows = false;
            dgDependants.MultiSelect = false;
            dgDependants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgDependants.AutoGenerateColumns = false;
            dgDependants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgDependants.RowHeadersVisible = false;

            // Ajoute les colonnes une seule fois
            if (dgDependants.Columns.Count == 0)
            {
                dgDependants.Columns.Add("colId", "ID");
                dgDependants.Columns.Add("colNom", "Nom");
                dgDependants.Columns.Add("colPrenom", "Prénom");
                dgDependants.Columns.Add("colSexe", "Sexe");
                dgDependants.Columns.Add("colDateNaissance", "Date de naissance");
                dgDependants.Columns.Add("colRemarque", "Remarque");
            }
        }

        // Charge les abonnements depuis la base et applique le filtre de recherche
        private void ChargerListeAbonnements(string filtre = "")
        {
            monDataContext = new DataClasses1DataContext();

            // Récupère les abonnements avec leur type d'abonnement
            _tousLesAbonnements = (
                from a in monDataContext.Abonnements
                join t in monDataContext.TypesAbonnement
                    on a.NoTypeAbonnement equals t.No
                orderby a.Nom, a.Prenom, a.Id
                select new ItemAbonnement
                {
                    Id = a.Id,
                    NomComplet = a.Prenom + " " + a.Nom,
                    Affichage = a.Id + " - " + a.Prenom + " " + a.Nom +
                                " (#" + t.No + " - " + t.Description + ")"
                }
            ).ToList();

            string terme = (filtre ?? string.Empty).Trim().ToLower();

            // Filtre par ID ou par nom/prénom si un texte est saisi
            var resultats = string.IsNullOrEmpty(terme)
                ? _tousLesAbonnements
                : _tousLesAbonnements.Where(x =>
                    x.Id.ToLower().Contains(terme) ||
                    x.NomComplet.ToLower().Contains(terme)
                ).ToList();

            cboAbonnement.DataSource = null;
            cboAbonnement.DisplayMember = "Affichage";
            cboAbonnement.ValueMember = "Id";
            cboAbonnement.DataSource = resultats;

            // Affiche le premier résultat ou vide les champs si la liste est vide
            if (resultats.Count > 0)
            {
                cboAbonnement.SelectedIndex = 0;
                AfficherDetailsAbonnement(resultats[0].Id);
                btnEnregistrerReabonnement.Enabled = true;
            }
            else
            {
                ViderDetailsAbonnement();
                btnEnregistrerReabonnement.Enabled = false;
            }
        }

        // Lance la recherche au clic sur Rechercher
        private void btnRechercher_Click(object sender, EventArgs e)
        {
            ChargerListeAbonnements(txtRecherche.Text.Trim());
        }

        // Lance la recherche quand l'utilisateur appuie sur Entrée
        private void txtRecherche_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                ChargerListeAbonnements(txtRecherche.Text.Trim());
            }
        }

        // Met à jour les informations affichées lorsque l'abonnement change
        private void cboAbonnement_SelectedIndexChanged(object sender, EventArgs e)
        {
            errReabonnement.Clear();

            if (cboAbonnement.SelectedValue == null)
            {
                ViderDetailsAbonnement();
                btnEnregistrerReabonnement.Enabled = false;
                return;
            }

            AfficherDetailsAbonnement(cboAbonnement.SelectedValue.ToString());
            btnEnregistrerReabonnement.Enabled = true;
        }

        // Affiche ou cache la zone de remarque et efface son texte si décochée
        private void checkRemarque_CheckedChanged(object sender, EventArgs e)
        {
            tbRemarque.Visible = checkRemarque.Checked;

            if (!checkRemarque.Checked)
            {
                tbRemarque.Text = string.Empty;
                errReabonnement.SetError(tbRemarque, string.Empty);
            }
            else
            {
                tbRemarque.Focus();
            }
        }

        // Affiche les coordonnées de l'abonné, sa date d'éligibilité et ses dépendants
        private void AfficherDetailsAbonnement(string idAbonnement)
        {
            // Charge l'abonné, son type et la date de son dernier réabonnement s'il existe
            var abonne = (
                from a in monDataContext.Abonnements
                join t in monDataContext.TypesAbonnement
                    on a.NoTypeAbonnement equals t.No
                where a.Id == idAbonnement
                select new
                {
                    a.Id,
                    a.Nom,
                    a.Prenom,
                    a.Sexe,
                    a.DateNaissance,
                    a.DateAbonnement,
                    a.NoCivique,
                    a.Rue,
                    a.Ville,
                    a.IdProvince,
                    a.CodePostal,
                    a.Telephone,
                    a.Cellulaire,
                    a.Courriel,
                    TypeDesc = "#" + t.No + " - " + t.Description,
                    DernierReab = (
                        from r in monDataContext.Reabonnements
                        where r.IdAbonnement == a.Id
                        orderby r.DateRenouvellement descending
                        select (DateTime?)r.DateRenouvellement
                    ).FirstOrDefault()
                }
            ).FirstOrDefault();

            if (abonne == null)
            {
                ViderDetailsAbonnement();
                return;
            }

            // Calcule l'âge actuel et la prochaine date possible (+1 an après la référence)
            int age = Utilitaires.CalculerAge(abonne.DateNaissance, DateTime.Today);
            DateTime dateRef = Utilitaires.ObtenirDateReference(abonne.DateAbonnement, abonne.DernierReab);
            DateTime prochaineEligible = dateRef.AddYears(1);

            // Remplit les champs texte de l'abonné
            txtIdAbonnement.Text = abonne.Id;
            txtTypeAbonnement.Text = abonne.TypeDesc;
            txtDateAbonnement.Text = abonne.DateAbonnement.ToString("yyyy-MM-dd");
            txtNom.Text = abonne.Nom;
            txtPrenom.Text = abonne.Prenom;
            txtSexe.Text = abonne.Sexe;
            txtDateNaissance.Text = $"{abonne.DateNaissance:yyyy-MM-dd} ({age} ans)";
            txtAdresse.Text = $"{abonne.NoCivique} {abonne.Rue}";
            txtVille.Text = abonne.Ville;
            txtProvince.Text = abonne.IdProvince;
            txtCodePostal.Text = Utilitaires.FormaterCodePostal(abonne.CodePostal);
            txtTelephone.Text = Utilitaires.FormaterTelephone(abonne.Telephone);
            txtCellulaire.Text = string.IsNullOrWhiteSpace(abonne.Cellulaire)
                ? "—"
                : Utilitaires.FormaterTelephone(abonne.Cellulaire);
            txtCourriel.Text = abonne.Courriel;
            txtDernierReabonnement.Text = abonne.DernierReab.HasValue
                ? abonne.DernierReab.Value.ToString("yyyy-MM-dd")
                : "Aucun";
            txtProchainEligible.Text = prochaineEligible.ToString("yyyy-MM-dd");

            // Charge les dépendants liés à cet abonnement
            if (dgDependants.Columns.Count > 0)
            {
                string idCible = (idAbonnement ?? string.Empty).Trim();

                var dependants = (
                    from d in monDataContext.Dependants
                    where d.IdAbonnement != null &&
                          d.IdAbonnement.Trim().ToLower() == idCible.ToLower()
                    orderby d.Id
                    select new
                    {
                        d.Id,
                        d.Nom,
                        d.Prenom,
                        d.Sexe,
                        d.DateNaissance,
                        Remarque = d.Remarque ?? string.Empty
                    }
                ).ToList();

                dgDependants.SuspendLayout();
                dgDependants.Rows.Clear();

                foreach (var dep in dependants)
                {
                    dgDependants.Rows.Add(
                        dep.Id,
                        dep.Nom,
                        dep.Prenom,
                        dep.Sexe,
                        dep.DateNaissance.ToString("yyyy-MM-dd"),
                        dep.Remarque
                    );
                }

                dgDependants.ResumeLayout();
            }
        }

        // Efface tous les champs de détail et les lignes de la grille
        private void ViderDetailsAbonnement()
        {
            txtIdAbonnement.Text = string.Empty;
            txtTypeAbonnement.Text = string.Empty;
            txtDateAbonnement.Text = string.Empty;
            txtNom.Text = string.Empty;
            txtPrenom.Text = string.Empty;
            txtSexe.Text = string.Empty;
            txtDateNaissance.Text = string.Empty;
            txtAdresse.Text = string.Empty;
            txtVille.Text = string.Empty;
            txtProvince.Text = string.Empty;
            txtCodePostal.Text = string.Empty;
            txtTelephone.Text = string.Empty;
            txtCellulaire.Text = string.Empty;
            txtCourriel.Text = string.Empty;
            txtDernierReabonnement.Text = string.Empty;
            txtProchainEligible.Text = string.Empty;

            dgDependants.Rows.Clear();
        }

        // Valide la sélection, le délai d'un an, l'absence de doublon et la remarque
        private bool ValiderReabonnement()
        {
            errReabonnement.Clear();

            string idAbonnement = cboAbonnement.SelectedValue?.ToString() ?? string.Empty;
            DateTime dateRenouvellement = dtpDateRenouvellement.Value.Date;

            // Vérifie qu'un abonnement est bien sélectionné
            if (string.IsNullOrWhiteSpace(idAbonnement))
            {
                errReabonnement.SetError(cboAbonnement, "Veuillez sélectionner un abonnement.");
                MessageBox.Show("Veuillez sélectionner un abonnement à renouveler.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Vérifie que l'abonnement existe toujours en base
            var abonne = monDataContext.Abonnements.FirstOrDefault(a => a.Id == idAbonnement);
            if (abonne == null)
            {
                errReabonnement.SetError(cboAbonnement, "L'abonnement sélectionné est introuvable.");
                MessageBox.Show("L'abonnement sélectionné est introuvable en base.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Récupère le dernier réabonnement pour déterminer la date de référence
            var dernierReab = (
                from r in monDataContext.Reabonnements
                where r.IdAbonnement == idAbonnement
                orderby r.DateRenouvellement descending
                select (DateTime?)r.DateRenouvellement
            ).FirstOrDefault();

            // Vérifie que la date est au moins 1 an après la date de référence
            DateTime dateRef = Utilitaires.ObtenirDateReference(abonne.DateAbonnement, dernierReab);
            DateTime dateMinimum = dateRef.AddYears(1);

            if (dateRenouvellement < dateMinimum)
            {
                errReabonnement.SetError(dtpDateRenouvellement,
                    $"Le réabonnement n'est possible qu'à partir du {dateMinimum:yyyy-MM-dd}.");
                MessageBox.Show(
                    $"Un abonnement ne peut être renouvelé qu'un an après l'abonnement ou le dernier réabonnement.\nProchaine date éligible : {dateMinimum:yyyy-MM-dd}.",
                    "Échéance non atteinte", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Vérifie qu'il n'existe pas déjà un réabonnement à cette même date
            bool doublon = monDataContext.Reabonnements.Any(r =>
                r.IdAbonnement == idAbonnement &&
                r.DateRenouvellement.Date == dateRenouvellement
            );

            if (doublon)
            {
                errReabonnement.SetError(dtpDateRenouvellement,
                    "Un réabonnement existe déjà pour cet abonné à cette date.");
                MessageBox.Show(
                    $"Un réabonnement existe déjà pour {idAbonnement} le {dateRenouvellement:yyyy-MM-dd}.",
                    "Renouvellement impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Vérifie la taille maximale de la remarque
            if (checkRemarque.Checked && tbRemarque.Text.Trim().Length > 100)
            {
                errReabonnement.SetError(tbRemarque, "La remarque ne peut pas dépasser 100 caractères.");
                MessageBox.Show("La remarque ne peut pas dépasser 100 caractères.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // Enregistre le réabonnement en base dans une transaction SQL
        private void btnEnregistrerReabonnement_Click(object sender, EventArgs e)
        {
            if (!ValiderReabonnement())
                return;

            string idAbonnement = cboAbonnement.SelectedValue?.ToString() ?? string.Empty;
            DateTime dateRenouvellement = dtpDateRenouvellement.Value.Date;
            string remarque = (checkRemarque.Checked && !string.IsNullOrWhiteSpace(tbRemarque.Text))
                ? tbRemarque.Text.Trim()
                : null;

            using (var ctx = new DataClasses1DataContext())
            {
                ctx.Connection.Open();
                var transaction = ctx.Connection.BeginTransaction();
                ctx.Transaction = transaction;

                try
                {
                    // Vérifie à nouveau l'absence de doublon dans la transaction
                    bool dejaRenouvele = ctx.Reabonnements.Any(r =>
                        r.IdAbonnement == idAbonnement &&
                        r.DateRenouvellement.Date == dateRenouvellement
                    );

                    if (dejaRenouvele)
                    {
                        transaction.Rollback();
                        MessageBox.Show(
                            $"Un réabonnement existe déjà pour {idAbonnement} le {dateRenouvellement:yyyy-MM-dd}.",
                            "Renouvellement impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        ChargerListeAbonnements(txtRecherche.Text.Trim());
                        return;
                    }

                    // Insère le nouveau réabonnement et valide la transaction
                    ctx.Reabonnements.InsertOnSubmit(new Reabonnements
                    {
                        IdAbonnement = idAbonnement,
                        DateRenouvellement = dateRenouvellement,
                        Remarque = remarque
                    });

                    ctx.SubmitChanges();
                    transaction.Commit();

                    MessageBox.Show(
                        $"Réabonnement enregistré pour {idAbonnement} le {dateRenouvellement:yyyy-MM-dd}.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    // Annule tout changement en cas d'erreur
                    try { transaction.Rollback(); } catch { }

                    MessageBox.Show(
                        $"Erreur lors de l'enregistrement (transaction annulée) :\n{ex.Message}",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Ferme le formulaire sans enregistrer
        private void btnAnnulerReabonnement_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}