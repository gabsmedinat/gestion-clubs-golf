using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmModifPrixDepensesAbonnement : Form
    {
        private class Tarif
        {
            public decimal Prix { get; set; }
            public decimal DepOblig { get; set; }
            public string Remarque { get; set; }
        }

        private readonly int _anneeCourante = DateTime.Today.Year;
        private List<TypesAbonnement> _types = new List<TypesAbonnement>();
        private List<PrixDepensesAbonnements> _tarifsBdd = new List<PrixDepensesAbonnements>(); // Tarifs déjà en base (verrouillés)
        private readonly Dictionary<int, Dictionary<int, Tarif>> _tarifs = new Dictionary<int, Dictionary<int, Tarif>>(); // Données en mémoire par année

        private int _anneeAffichee = 0;
        private bool _chargementEnCours = false;

        // Initialise le formulaire
        public frmModifPrixDepensesAbonnement()
        {
            InitializeComponent();
        }

        // Charge la grille et les données au démarrage de l'écran
        private void frmModifPrixDepensesAbonnement_Load(object sender, EventArgs e)
        {
            ConfigurerGrille();
            ChargerDepuisBase();
            AfficherAnnee();
        }

        // Vérifie si le tarif peut être modifié pour l'année et le type donnés
        private bool EstModifiable(int annee, int noType)
        {
            return annee >= _anneeCourante && !TarifExisteEnBdd(annee, noType);
        }

        // Vérifie si un tarif existe déjà en base pour cette année et ce type
        private bool TarifExisteEnBdd(int annee, int noType)
        {
            return _tarifsBdd.Any(p => p.NoTypeAbonnement == noType && p.Annee == annee);
        }

        // Retourne la raison pour laquelle une cellule est verrouillée
        private string MotifNonModifiable(int annee, int noType)
        {
            if (annee < _anneeCourante)
                return "Année passée : tarifs verrouillés.";
            if (TarifExisteEnBdd(annee, noType))
                return $"Tarif déjà enregistré pour {annee} : une seule modification par année.";
            return string.Empty;
        }

        // Configure les colonnes, l'affichage et les événements de la grille
        private void ConfigurerGrille()
        {
            dgTypesAbonnement.Enabled = true;
            dgTypesAbonnement.ReadOnly = false;
            dgTypesAbonnement.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;

            dgTypesAbonnement.AllowUserToAddRows = false;
            dgTypesAbonnement.AllowUserToDeleteRows = false;
            dgTypesAbonnement.MultiSelect = false;
            dgTypesAbonnement.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgTypesAbonnement.AutoGenerateColumns = false;
            dgTypesAbonnement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgTypesAbonnement.RowHeadersVisible = false;

            dgTypesAbonnement.Columns.Clear();

            dgTypesAbonnement.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNo",
                HeaderText = "No",
                ReadOnly = true
            });

            dgTypesAbonnement.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDescription",
                HeaderText = "Description",
                ReadOnly = true
            });

            dgTypesAbonnement.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAnnee",
                HeaderText = "Année",
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dgTypesAbonnement.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrix",
                HeaderText = "Prix ($)",
                ReadOnly = false,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "C2"
                }
            });

            dgTypesAbonnement.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDepensesObligatoires",
                HeaderText = "Dépenses obligatoires ($)",
                ReadOnly = false,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "C2"
                }
            });

            dgTypesAbonnement.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRemarque",
                HeaderText = "Remarque",
                ReadOnly = true
            });

            dgTypesAbonnement.CellValidating += dgTypesAbonnement_CellValidating;
            dgTypesAbonnement.CellEndEdit += dgTypesAbonnement_CellEndEdit;
        }

        // Affiche dans la grille les tarifs de l'année sélectionnée
        private void AfficherAnnee()
        {
            if (cboAnnee.SelectedItem == null)
                return;

            _anneeAffichee = (int)cboAnnee.SelectedItem;
            var dicoAnnee = _tarifs[_anneeAffichee];

            dgTypesAbonnement.SuspendLayout();
            dgTypesAbonnement.Rows.Clear();

            foreach (var type in _types)
            {
                Tarif t = dicoAnnee[type.No];

                int idx = dgTypesAbonnement.Rows.Add(
                    type.No,
                    type.Description,
                    _anneeAffichee,
                    t.Prix,
                    t.DepOblig,
                    t.Remarque
                );

                bool modifiable = EstModifiable(_anneeAffichee, type.No);
                string motif = MotifNonModifiable(_anneeAffichee, type.No);

                foreach (string nomCol in new[] { "colPrix", "colDepensesObligatoires" })
                {
                    var cell = dgTypesAbonnement.Rows[idx].Cells[nomCol];
                    cell.ReadOnly = !modifiable;
                    cell.Style.BackColor = modifiable ? Color.White : Color.Gainsboro;
                    cell.Style.ForeColor = modifiable ? Color.Black : Color.DimGray;
                    cell.ToolTipText = motif;
                }
            }

            dgTypesAbonnement.ResumeLayout();
        }

        // Sauvegarde en mémoire les valeurs modifiées dans la grille
        private void SauvegarderGrilleEnMemoire()
        {
            if (_anneeAffichee == 0 || dgTypesAbonnement.Rows.Count == 0)
                return;

            dgTypesAbonnement.EndEdit();

            foreach (DataGridViewRow row in dgTypesAbonnement.Rows)
            {
                if (row.Cells["colPrix"].ReadOnly)
                    continue;

                if (!TryParseMontant(row.Cells["colPrix"].Value, out decimal prix) ||
                    !TryParseMontant(row.Cells["colDepensesObligatoires"].Value, out decimal depOblig))
                    continue;

                int noType = Convert.ToInt32(row.Cells["colNo"].Value);
                _tarifs[_anneeAffichee][noType].Prix = prix;
                _tarifs[_anneeAffichee][noType].DepOblig = depOblig;
            }
        }

        // Valide qu'un montant saisi est positif et a au plus 2 décimales
        private void dgTypesAbonnement_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var cell = dgTypesAbonnement.Rows[e.RowIndex].Cells[e.ColumnIndex];
            if (cell.ReadOnly)
                return;

            string col = dgTypesAbonnement.Columns[e.ColumnIndex].Name;
            if (col != "colPrix" && col != "colDepensesObligatoires")
                return;

            string nom = col == "colPrix" ? "Le prix" : "Les dépenses obligatoires";
            string texte = (e.FormattedValue?.ToString() ?? string.Empty).Trim();

            if (!TryParseMontant(texte, out decimal montant))
            {
                MessageBox.Show(nom + " doit être un montant valide.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
            else if (montant < 0m)
            {
                MessageBox.Show(nom + " ne peut pas être négatif.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
            else if (decimal.Round(montant, 2) != montant)
            {
                MessageBox.Show(nom + " ne peut avoir plus de 2 décimales.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        // Reconvertit la valeur éditée en decimal pour garder le format monétaire
        private void dgTypesAbonnement_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string col = dgTypesAbonnement.Columns[e.ColumnIndex].Name;
            if (col == "colPrix" || col == "colDepensesObligatoires")
            {
                var cell = dgTypesAbonnement.Rows[e.RowIndex].Cells[e.ColumnIndex];
                if (TryParseMontant(cell.Value, out decimal m))
                    cell.Value = m;
            }
        }

        // Convertit une valeur en decimal en acceptant les formats courant et invariant
        private bool TryParseMontant(object valeur, out decimal montant)
        {
            montant = 0m;
            if (valeur == null)
                return false;

            if (valeur is decimal decVal)
            {
                montant = decVal;
                return true;
            }

            string texte = valeur.ToString()
                .Replace("$", string.Empty)
                .Replace("\u00A0", " ")
                .Trim();

            return decimal.TryParse(texte, NumberStyles.Number, CultureInfo.CurrentCulture, out montant)
                || decimal.TryParse(texte, NumberStyles.Number, CultureInfo.InvariantCulture, out montant);
        }

        // Charge les types d'abonnement et les tarifs depuis la base de données
        private void ChargerDepuisBase()
        {
            _chargementEnCours = true;
            try
            {
                _tarifs.Clear();

                using (var ctx = new DataClasses1DataContext())
                {
                    _types = ctx.TypesAbonnement.OrderBy(t => t.No).ToList();
                    _tarifsBdd = ctx.PrixDepensesAbonnements.ToList();
                }

                foreach (var p in _tarifsBdd)
                {
                    if (!_tarifs.ContainsKey(p.Annee))
                        _tarifs[p.Annee] = new Dictionary<int, Tarif>();

                    _tarifs[p.Annee][p.NoTypeAbonnement] = new Tarif
                    {
                        Prix = p.Prix,
                        DepOblig = p.DepensesObligatoires,
                        Remarque = p.Remarque ?? string.Empty
                    };
                }

                CompleterAnnee(_anneeCourante);

                RemplirComboAnnees();
                cboAnnee.SelectedItem = _anneeCourante;
            }
            finally
            {
                _chargementEnCours = false;
            }
        }

        // Remplit en mémoire les types manquants d'une année avec le dernier tarif connu
        private void CompleterAnnee(int annee)
        {
            if (!_tarifs.ContainsKey(annee))
                _tarifs[annee] = new Dictionary<int, Tarif>();

            foreach (var type in _types)
            {
                if (_tarifs[annee].ContainsKey(type.No))
                    continue;

                int anneeSource = _tarifs.Keys
                    .Where(a => a < annee && _tarifs[a].ContainsKey(type.No))
                    .OrderByDescending(a => a)
                    .FirstOrDefault();

                if (anneeSource > 0)
                {
                    var src = _tarifs[anneeSource][type.No];
                    _tarifs[annee][type.No] = new Tarif { Prix = src.Prix, DepOblig = src.DepOblig, Remarque = src.Remarque };
                }
                else
                {
                    _tarifs[annee][type.No] = new Tarif { Prix = 0m, DepOblig = 0m, Remarque = string.Empty };
                }
            }
        }

        // Met à jour la liste des années dans la liste déroulante
        private void RemplirComboAnnees()
        {
            cboAnnee.Items.Clear();
            foreach (int an in _tarifs.Keys.OrderByDescending(a => a))
                cboAnnee.Items.Add(an);
        }

        // Sélectionne une année dans la liste déroulante sans déclencher de sauvegarde
        private void SelectionnerAnnee(int annee)
        {
            _chargementEnCours = true;
            try
            {
                if (cboAnnee.Items.Contains(annee))
                    cboAnnee.SelectedItem = annee;
                else
                    cboAnnee.SelectedItem = _anneeCourante;
            }
            finally
            {
                _chargementEnCours = false;
            }
        }

        // Sauvegarde l'année courante puis affiche la nouvelle année choisie
        private void cboAnnee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_chargementEnCours || cboAnnee.SelectedItem == null)
                return;

            SauvegarderGrilleEnMemoire();
            AfficherAnnee();
        }

        // Ajoute une nouvelle année future en mémoire et l'affiche dans la grille
        private void btnAjouterAnnee_Click(object sender, EventArgs e)
        {
            SauvegarderGrilleEnMemoire();

            int anneeMin = _anneeCourante + 1;
            int anneeMax = Math.Max(anneeMin + 20, 2100);
            int anneeSuggeree = Math.Max(anneeMin, _tarifs.Keys.Max() + 1);

            int? nouvelleAnnee = DemanderAnnee(Math.Min(anneeSuggeree, anneeMax), anneeMin, anneeMax);
            if (!nouvelleAnnee.HasValue)
                return;

            int annee = nouvelleAnnee.Value;

            if (_tarifs.ContainsKey(annee))
            {
                SelectionnerAnnee(annee);
                AfficherAnnee();
                MessageBox.Show($"L'année {annee} existe déjà.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            CompleterAnnee(annee);

            _chargementEnCours = true;
            try
            {
                RemplirComboAnnees();
                cboAnnee.SelectedItem = annee;
            }
            finally
            {
                _chargementEnCours = false;
            }

            AfficherAnnee();
        }

        // Ouvre une boîte de dialogue avec un DateTimePicker borné au minimum autorisé
        private int? DemanderAnnee(int anneeParDefaut, int anneeMin, int anneeMax)
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Ajouter une année tarifaire";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MinimizeBox = false;
                dlg.MaximizeBox = false;
                dlg.ClientSize = new Size(300, 125);

                var lbl = new Label
                {
                    Text = $"Choisissez une année (minimum {anneeMin}) :",
                    Left = 15,
                    Top = 15,
                    AutoSize = true
                };

                var dtpAnnee = new DateTimePicker
                {
                    Left = 15,
                    Top = 42,
                    Width = 270,
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = "yyyy",
                    ShowUpDown = true,
                    MinDate = new DateTime(anneeMin, 1, 1),
                    MaxDate = new DateTime(anneeMax, 12, 31),
                    Value = new DateTime(Math.Max(anneeMin, Math.Min(anneeMax, anneeParDefaut)), 1, 1)
                };

                var btnOk = new Button
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Left = 125,
                    Top = 82,
                    Width = 75
                };

                var btnAnnulerDlg = new Button
                {
                    Text = "Annuler",
                    DialogResult = DialogResult.Cancel,
                    Left = 210,
                    Top = 82,
                    Width = 75
                };

                dlg.Controls.AddRange(new Control[] { lbl, dtpAnnee, btnOk, btnAnnulerDlg });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnAnnulerDlg;

                return dlg.ShowDialog(this) == DialogResult.OK ? (int?)dtpAnnee.Value.Year : null;
            }
        }

        // Enregistre les nouveaux tarifs en base dans une transaction SQL
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (cboAnnee.SelectedItem == null)
                return;

            dgTypesAbonnement.EndEdit();
            SauvegarderGrilleEnMemoire();

            var aInserer = new List<(int Annee, int NoType, Tarif Tarif)>();

            foreach (int annee in _tarifs.Keys.Where(a => a >= _anneeCourante).OrderBy(a => a))
            {
                foreach (var kv in _tarifs[annee].OrderBy(k => k.Key))
                {
                    if (EstModifiable(annee, kv.Key))
                        aInserer.Add((annee, kv.Key, kv.Value));
                }
            }

            if (aInserer.Count == 0)
            {
                MessageBox.Show("Aucun tarif à enregistrer : tous les tarifs existent déjà pour ces années.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string annees = string.Join(", ", aInserer.Select(x => x.Annee).Distinct());
            var confirmation = MessageBox.Show(
                $"Les tarifs seront enregistrés pour : {annees}.\n\n" +
                "Un tarif enregistré ne pourra plus être modifié pour cette année. Continuer ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
                return;

            int anneeAvant = _anneeAffichee;

            //Tables concernées PrixDepensesAbonnements,TypesAbonnement
            using (var ctx = new DataClasses1DataContext())
            {
                ctx.Connection.Open();
                var transaction = ctx.Connection.BeginTransaction();
                ctx.Transaction = transaction;

                try
                {
                    foreach (var x in aInserer)
                    {
                        bool existeDeja = ctx.PrixDepensesAbonnements
                            .Any(p => p.NoTypeAbonnement == x.NoType && p.Annee == x.Annee);

                        if (existeDeja)
                            throw new InvalidOperationException(
                                $"Le type #{x.NoType} a déjà un tarif pour {x.Annee}.");

                        ctx.PrixDepensesAbonnements.InsertOnSubmit(new PrixDepensesAbonnements
                        {
                            NoTypeAbonnement = x.NoType,
                            Annee = x.Annee,
                            Prix = x.Tarif.Prix,
                            DepensesObligatoires = x.Tarif.DepOblig,
                            Remarque = string.IsNullOrEmpty(x.Tarif.Remarque) ? null : x.Tarif.Remarque
                        });
                    }

                    ctx.SubmitChanges();
                    transaction.Commit();

                    MessageBox.Show("Les tarifs ont été enregistrés.", "Sauvegarde",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ChargerDepuisBase();
                    SelectionnerAnnee(anneeAvant);
                    AfficherAnnee();
                }
                catch (Exception ex)
                {
                    try { transaction.Rollback(); } catch { }

                    MessageBox.Show("Erreur lors de l'enregistrement (transaction annulée) : " + ex.Message,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Annule les modifications locales en rechargeant les données de la base
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            int anneeAvant = _anneeAffichee;

            ChargerDepuisBase();
            SelectionnerAnnee(anneeAvant);
            AfficherAnnee();
        }

        // Ferme le formulaire
        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}