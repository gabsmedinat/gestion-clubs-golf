
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmGestionEmployes : Form
    {
        private DataClasses1DataContext monDataContext =
            new DataClasses1DataContext();

        private List<Employes> _tousLesEmployes =
            new List<Employes>();
        private readonly int _noUtilisateurConnecte;

        // Initialise le formulaire
        public frmGestionEmployes(int noUtilisateurConnecte)
        {
            InitializeComponent();
            this._noUtilisateurConnecte = noUtilisateurConnecte;

            btnSupprimerEmploye.Click += btnSupprimer_Click;
            dgEmployes.CellFormatting += dgvEmploye_CellFormatting;
        }

        // Chargement du formulaire
        private void frmFicheEmployes_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(242, 244, 247);
            this.Font = new Font("Segoe UI", 9.5F);

            ConfigurerTitre();
            ConfigurerRechercheEtBoutons();
            ConfigurerGrille();
            ChargerEmployes();
        }

        // Met en forme le titre principal
        private void ConfigurerTitre()
        {
            lblTitre.AutoSize = true;
            lblTitre.Text = "Liste des employés";
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitre.ForeColor = Color.FromArgb(28, 32, 38);
        }

        // Met en forme la recherche et les boutons
        private void ConfigurerRechercheEtBoutons()
        {
            txtRecherche.Font = new Font("Segoe UI", 9.5F);
            txtRecherche.BackColor = Color.White;
            txtRecherche.ForeColor = Color.FromArgb(33, 37, 41);
            txtRecherche.BorderStyle = BorderStyle.FixedSingle;

            AppliquerStyleBouton(
                btnActualiser,
                Color.White,
                Color.FromArgb(40, 45, 52),
                Color.FromArgb(205, 212, 220),
                false);

            AppliquerStyleBouton(
                btnAjouterEmploye,
                Color.FromArgb(39, 134, 78),
                Color.White,
                Color.FromArgb(39, 134, 78),
                true);

            AppliquerStyleBouton(
                btnModifierEmploye,
                Color.White,
                Color.FromArgb(40, 45, 52),
                Color.FromArgb(205, 212, 220),
                false);

            AppliquerStyleBouton(
                btnSupprimerEmploye,
                Color.FromArgb(206, 58, 68),
                Color.White,
                Color.FromArgb(206, 58, 68),
                true);

            AppliquerStyleBouton(
                btnFermer,
                Color.White,
                Color.FromArgb(40, 45, 52),
                Color.FromArgb(205, 212, 220),
                false);
        }

        // Applique le style aux boutons
        private void AppliquerStyleBouton(
            Button btn,
            Color fond,
            Color texte,
            Color bordure,
            bool gras)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = fond;
            btn.ForeColor = texte;
            btn.FlatAppearance.BorderColor = bordure;
            btn.FlatAppearance.BorderSize = 1;
            btn.Font = new Font(
                "Segoe UI",
                9.5F,
                gras ? FontStyle.Bold : FontStyle.Regular);

            btn.Cursor = Cursors.Hand;
        }

        // Configure la grille des employés
        private void ConfigurerGrille()
        {
            dgEmployes.ReadOnly = true;
            dgEmployes.AllowUserToAddRows = false;
            dgEmployes.AllowUserToDeleteRows = false;
            dgEmployes.AllowUserToResizeRows = false;

            dgEmployes.MultiSelect = false;
            dgEmployes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            // Générer automatiquement les colonnes
            dgEmployes.AutoGenerateColumns = true;

            dgEmployes.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;

            dgEmployes.RowHeadersVisible = false;

            dgEmployes.BackgroundColor = Color.White;
            dgEmployes.BorderStyle = BorderStyle.None;

            dgEmployes.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgEmployes.GridColor =
                Color.FromArgb(235, 238, 242);

            // En-têtes
            dgEmployes.EnableHeadersVisualStyles = false;

            dgEmployes.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

            dgEmployes.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(247, 249, 251);

            dgEmployes.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(45, 52, 60);

            dgEmployes.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            dgEmployes.ColumnHeadersDefaultCellStyle.Padding =
                new Padding(6, 4, 6, 4);

            dgEmployes.ColumnHeadersHeight = 36;

            // Lignes
            dgEmployes.DefaultCellStyle.BackColor = Color.White;

            dgEmployes.DefaultCellStyle.ForeColor =
                Color.FromArgb(33, 37, 41);

            dgEmployes.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F);

            dgEmployes.DefaultCellStyle.Padding =
                new Padding(6, 2, 6, 2);

            dgEmployes.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(219, 234, 254);

            dgEmployes.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(23, 37, 84);

            dgEmployes.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(250, 251, 253);

            dgEmployes.RowTemplate.Height = 30;
        }

        // Charge les employés depuis la base de données
        private void ChargerEmployes(string filtre = "")
        {
            monDataContext = new DataClasses1DataContext();

            _tousLesEmployes = monDataContext.Employes.ToList();

            // Afficher les employés
            dgEmployes.DataSource = null;
            dgEmployes.DataSource = _tousLesEmployes;

            // Masquer la colonne du mot de passe
            if (dgEmployes.Columns.Contains("MotDePasse"))
            {
                dgEmployes.Columns["MotDePasse"].Visible = false;
            }

            // Afficher le mot de passe sous forme de points
            /*if (dgEmployes.Columns.Contains("MotDePasse"))
            {
                dgEmployes.Columns["MotDePasse"].Visible = true;
                dgEmployes.Columns["MotDePasse"].DefaultCellStyle =
                    new DataGridViewCellStyle
                    {
                        Format = ""
                    };
            }*/
            // Masquer les deux dernières colonnes
            if (dgEmployes.Columns.Count >= 2)
            {
                dgEmployes.Columns[dgEmployes.Columns.Count - 1].Visible = false;
                dgEmployes.Columns[dgEmployes.Columns.Count - 2].Visible = false;
            }

            // Appliquer le filtre
            AppliquerFiltre(filtre);
        }

        // Filtre les employés selon les colonnes visibles
        private void AppliquerFiltre(string filtre)
        {
            string terme = (filtre ?? string.Empty).Trim();

            // Retirer la cellule courante avant de masquer des lignes
            dgEmployes.CurrentCell = null;

            foreach (DataGridViewRow ligne in dgEmployes.Rows)
            {
                bool correspond = string.IsNullOrEmpty(terme);

                if (!correspond)
                {
                    foreach (DataGridViewCell cellule in ligne.Cells)
                    {
                        if (cellule.Visible && cellule.Value != null)
                        {
                            if (cellule.Value.ToString().IndexOf(
                                terme,
                                StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                correspond = true;
                                break;
                            }
                        }
                    }
                }

                ligne.Visible = correspond;
            }

            // Activer ou désactiver les boutons
            bool aSelection = dgEmployes.Rows
                .Cast<DataGridViewRow>()
                .Any(ligne => ligne.Visible);

            btnModifierEmploye.Enabled = aSelection;
            btnSupprimerEmploye.Enabled = aSelection;
        }

        // Recherche pendant la saisie
        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            AppliquerFiltre(txtRecherche.Text);
        }

        // Actualiser la liste
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            txtRecherche.Clear();
            ChargerEmployes();
        }
        private void dgEmployes_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
            {

        }

        //Cette methode permet de modifier l'affichage des données dans la dataGridview
        private void dgvEmploye_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colonne = dgEmployes.Columns[e.ColumnIndex].DataPropertyName;

            if (colonne == "MotDePasse" && e.Value != null)
            {
                e.Value = new string('•', 20);
                e.FormattingApplied = true;
            }
            else if (colonne == "Sexe" && e.Value != null)
            {
                string code = e.Value.ToString().Trim().ToUpper();

                if (code == "H")
                {
                    e.Value = "Homme";
                    e.FormattingApplied = true;
                }
                else if (code == "F")
                {
                    e.Value = "Femme";
                    e.FormattingApplied = true;
                }
            }
        }

        //Supprimer un employé
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgEmployes.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez une ligne dans la liste avant de supprimer.",
                    "Sélection requise", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //object valNo = dgEmployes.CurrentRow.Cells["colNo"]?.Value;
            object valNo = dgEmployes.CurrentRow.Cells
            .Cast<DataGridViewCell>()
            .FirstOrDefault(c => c.OwningColumn.DataPropertyName == "No")?.Value;
            if (valNo == null || !int.TryParse(valNo.ToString(), out int noEmploye))
            {
                MessageBox.Show("Impossible de récupérer le numéro de l'employé sélectionné.",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 1. Empêcher l'auto-suppression pour un administrateur ou un membre de la direction
            if (noEmploye == _noUtilisateurConnecte)
            {
                MessageBox.Show("Vous ne pouvez pas supprimer votre propre compte.",
                    "Action refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (DataClasses1DataContext db = new DataClasses1DataContext())
            {
                var emp = db.Employes.FirstOrDefault(x => x.No == noEmploye);
                if (emp == null)
                {
                    MessageBox.Show("Cet employé n'existe plus dans la base de données.",
                        "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerEmployes();
                    return;
                }

                var typeEmp = db.TypesEmploye.FirstOrDefault(t => t.No == emp.NoTypeEmploye);
                bool estAdmin = typeEmp != null &&
                    typeEmp.Description.StartsWith("admin", StringComparison.OrdinalIgnoreCase);

                // 2. L'administrateur ne peut jamais être supprimé
                if (estAdmin)
                {
                    MessageBox.Show("Impossible de supprimer l'administrateur.",
                        "Action refusée", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 3. Un employé qui offre des services ne peut pas être supprimé
                // Adapte la condition selon ta table de services dans le DBML
                bool offreDesServices = db.Services.Any(s => s.NoEmploye == emp.No);
                if (offreDesServices)
                {
                    MessageBox.Show("Impossible de supprimer un employé qui offre des services.",
                        "Action refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirmation = MessageBox.Show(
                    $"Voulez-vous vraiment supprimer {emp.Prenom} {emp.Nom} (n° {emp.No}) ?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmation != DialogResult.Yes)
                    return;

                db.Connection.Open();
                var transaction = db.Connection.BeginTransaction();
                db.Transaction = transaction;

                try
                {
                    db.Employes.DeleteOnSubmit(emp);
                    db.SubmitChanges();
                    transaction.Commit();

                    MessageBox.Show("Employé supprimé avec succès.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ChargerEmployes(txtRecherche.Text);
                }
                catch (System.Data.Linq.ChangeConflictException)
                {
                    try { transaction.Rollback(); } catch { }
                    MessageBox.Show("Les données de cet employé ont été modifiées entre-temps.",
                        "Conflit d'accès", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ChargerEmployes(txtRecherche.Text);
                }
                catch (Exception ex)
                {
                    try { transaction.Rollback(); } catch { }
                    MessageBox.Show("Erreur à la suppression : " + ex.Message,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            using (var fiche = new frmFicheEmploye())          // sans numéro = ajout
            {
                if (fiche.ShowDialog(this) == DialogResult.OK)
                    ConfigurerGrille();                           // recharge la liste
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgEmployes.CurrentRow == null)
            {
                MessageBox.Show("Sélectionnez d'abord un employé.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int no = Convert.ToInt32(dgEmployes.CurrentRow.Cells["No"].Value);

            using (var fiche = new frmFicheEmploye(no))        // avec numéro = modification
            {
                if (fiche.ShowDialog(this) == DialogResult.OK)
                    ConfigurerGrille();
            }
        }
    }
}
