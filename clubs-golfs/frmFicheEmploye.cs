using System;
using System.Data.Linq;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmFicheEmploye : Form
    {
        private const int AgeMin = 16;
        private const int AgeMax = 65;
        private const decimal SalaireMin = 17.00m;
        private const decimal SalaireMax = 500.00m;

        private readonly Utilitaires _util = new Utilitaires();
        private readonly ErrorProvider _erreurs = new ErrorProvider();
        private readonly int? _noEmploye; // null = ajout, sinon = modification

        // Initialise le formulaire (ajout si null, modification si un numéro est passé)
        public frmFicheEmploye(int? noEmploye = null)
        {
            InitializeComponent();
            _noEmploye = noEmploye;
        }

        // Configure les contrôles, charge les listes et prépare le mode ajout ou modification
        private void frmFicheEmploye_Load(object sender, EventArgs e)
        {
            txtNoEmp.ReadOnly = true;
            txtRue.MaxLength = 30;
            txtVille.MaxLength = 20;
            txtMotDePasse.MaxLength = 72;
            txtMotDePasse.UseSystemPasswordChar = true;

            mtxtCodePostal.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            mtxtTelephone.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            mtxtCellulaire.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;

            _util.chargerProvinces(cboProvince);
            Utilitaires.ChargerComboSexe(cboSexe);

            if (_noEmploye.HasValue)
                AfficherEmploye(_noEmploye.Value);
            else
                PreparerAjout();
        }

        // Réinitialise les champs et affiche l'aperçu du prochain numéro pour un ajout
        private void PreparerAjout()
        {
            Text = "Ajouter un employé";
            _erreurs.Clear();

            ChargerTypesEmploye(true);
            cboTypeEmploye.SelectedIndex = -1;
            cboTypeEmploye.Enabled = true;

            AfficherApercuProchainNo();

            txtNom.Clear();
            txtPrenom.Clear();
            cboSexe.SelectedIndex = -1;
            dtpNaissanceEmp.Value = DateTime.Today.AddYears(-AgeMin);
            nudNoCivique.Value = nudNoCivique.Minimum < 1 ? 1 : nudNoCivique.Minimum;
            txtRue.Clear();
            txtVille.Clear();
            cboProvince.SelectedValue = "QC";
            mtxtCodePostal.Clear();
            mtxtTelephone.Clear();
            mtxtCellulaire.Clear();
            txtCourriel.Clear();
            txtMotDePasse.Clear();
            nudSalaire.Value = SalaireMin;
            checkRemarque.Checked = false;
            txtRemarque.Clear();
            txtRemarque.Enabled = false;
        }

        // Charge les données d'un employé existant en verrouillant le numéro et le type
        private void AfficherEmploye(int no)
        {
            using (var ctx = new DataClasses1DataContext())
            {
                var emp = ctx.Employes.FirstOrDefault(x => x.No == no);
                if (emp == null)
                {
                    MessageBox.Show("Employé introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                Text = "Modifier un employé";
                _erreurs.Clear();

                ChargerTypesEmploye(false);
                cboTypeEmploye.SelectedValue = emp.NoTypeEmploye;
                cboTypeEmploye.Enabled = false;

                txtNoEmp.Text = emp.No.ToString();
                txtNom.Text = emp.Nom;
                txtPrenom.Text = emp.Prenom;
                cboSexe.SelectedValue = emp.Sexe;
                dtpNaissanceEmp.Value = DateTime.Today.AddYears(-emp.Age);
                nudNoCivique.Value = emp.NoCivique;
                txtRue.Text = emp.Rue;
                txtVille.Text = emp.Ville;
                cboProvince.SelectedValue = emp.IdProvince;
                mtxtCodePostal.Text = emp.CodePostal;
                mtxtTelephone.Text = emp.Telephone;
                mtxtCellulaire.Text = emp.Cellulaire ?? string.Empty;
                txtCourriel.Text = emp.Courriel;
                txtMotDePasse.Clear();
                nudSalaire.Value = emp.SalaireHoraire;

                checkRemarque.Checked = !string.IsNullOrEmpty(emp.Remarque);
                txtRemarque.Text = emp.Remarque ?? string.Empty;
                txtRemarque.Enabled = checkRemarque.Checked;
            }
        }

        // Remplit la liste des types d'employés (exclut l'administrateur en mode ajout)
        private void ChargerTypesEmploye(bool exclureAdmin)
        {
            using (var ctx = new DataClasses1DataContext())
            {
                var liste = ctx.TypesEmploye.OrderBy(t => t.No).ToList();
                if (exclureAdmin)
                    liste = liste.Where(t => !t.Description.StartsWith("admin", StringComparison.OrdinalIgnoreCase)).ToList();

                cboTypeEmploye.DisplayMember = "Description";
                cboTypeEmploye.ValueMember = "No";
                cboTypeEmploye.DataSource = liste;
            }
        }

        // Calcule le prochain numéro d'employé disponible
        private int ObtenirProchainNo(DataClasses1DataContext ctx)
        {
            return ctx.Employes.Any() ? ctx.Employes.Max(x => x.No) + 1 : 1;
        }

        // Affiche l'aperçu du prochain numéro disponible dans txtNoEmp
        private void AfficherApercuProchainNo()
        {
            using (var ctx = new DataClasses1DataContext())
            {
                txtNoEmp.Text = ObtenirProchainNo(ctx).ToString();
            }
        }

        // Active ou désactive le champ remarque selon la case à cocher
        private void checkRemarque_CheckedChanged(object sender, EventArgs e)
        {
            txtRemarque.Enabled = checkRemarque.Checked;
            if (!checkRemarque.Checked)
                txtRemarque.Clear();
        }

        // Valide tous les champs obligatoires et les règles métier
        private bool ValiderFormulaire()
        {
            _erreurs.Clear();
            bool valide = true;

            if (!_noEmploye.HasValue && cboTypeEmploye.SelectedValue == null)
            {
                _erreurs.SetError(cboTypeEmploye, "Choisissez un type d'employé.");
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                _erreurs.SetError(txtNom, "Le nom est obligatoire.");
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                _erreurs.SetError(txtPrenom, "Le prénom est obligatoire.");
                valide = false;
            }

            if (cboSexe.SelectedIndex < 0 || cboSexe.SelectedValue == null || string.IsNullOrWhiteSpace(cboSexe.SelectedValue.ToString()))
            {
                _erreurs.SetError(cboSexe, "Veuillez sélectionner un sexe.");
                valide = false;
            }

            int age = Utilitaires.CalculerAge(dtpNaissanceEmp.Value.Date, DateTime.Today);
            if (age < AgeMin || age > AgeMax)
            {
                _erreurs.SetError(dtpNaissanceEmp, $"L'âge doit être entre {AgeMin} et {AgeMax} ans.");
                valide = false;
            }

            if (nudNoCivique.Value <= 0)
            {
                _erreurs.SetError(nudNoCivique, "Le numéro civique est obligatoire.");
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(txtRue.Text))
            {
                _erreurs.SetError(txtRue, "La rue est obligatoire.");
                valide = false;
            }

            if (string.IsNullOrWhiteSpace(txtVille.Text))
            {
                _erreurs.SetError(txtVille, "La ville est obligatoire.");
                valide = false;
            }

            if (cboProvince.SelectedValue == null)
            {
                _erreurs.SetError(cboProvince, "Choisissez une province.");
                valide = false;
            }

            if (!Regex.IsMatch(mtxtCodePostal.Text, @"^[ABCEGHJ-NPRSTVXY]\d[ABCEGHJ-NPRSTV-Z]\d[ABCEGHJ-NPRSTV-Z]\d$"))
            {
                _erreurs.SetError(mtxtCodePostal, "Code postal invalide.");
                valide = false;
            }

            if (mtxtTelephone.Text.Length != 10)
            {
                _erreurs.SetError(mtxtTelephone, "Le téléphone doit contenir 10 chiffres.");
                valide = false;
            }

            if (mtxtCellulaire.Text.Length > 0 && mtxtCellulaire.Text.Length != 10)
            {
                _erreurs.SetError(mtxtCellulaire, "Le cellulaire doit contenir 10 chiffres.");
                valide = false;
            }

            string courriel = txtCourriel.Text.Trim();
            if (string.IsNullOrWhiteSpace(courriel) || !Regex.IsMatch(courriel, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$"))
            {
                _erreurs.SetError(txtCourriel, "Courriel invalide.");
                valide = false;
            }
            else
            {
                int noActuel = _noEmploye ?? 0;
                using (var ctx = new DataClasses1DataContext())
                {
                    if (ctx.Employes.Any(x => x.Courriel == courriel && x.No != noActuel))
                    {
                        _erreurs.SetError(txtCourriel, "Ce courriel est déjà utilisé.");
                        valide = false;
                    }
                }
            }

            if (nudSalaire.Value < SalaireMin || nudSalaire.Value > SalaireMax)
            {
                _erreurs.SetError(nudSalaire, $"Le salaire doit être entre {SalaireMin:N2} $ et {SalaireMax:N2} $.");
                valide = false;
            }

            if (txtMotDePasse.Text.Length > 0 && txtMotDePasse.Text.Length < 8)
            {
                _erreurs.SetError(txtMotDePasse, "Le mot de passe doit contenir au moins 8 caractères.");
                valide = false;
            }

            return valide;
        }

        // Enregistre l'ajout ou la modification dans une transaction SQL avec gestion des conflits
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            if (!ValiderFormulaire())
                return;

            using (var ctx = new DataClasses1DataContext())
            {
                ctx.Connection.Open();
                var transaction = ctx.Connection.BeginTransaction();
                ctx.Transaction = transaction;

                try
                {
                    if (_noEmploye.HasValue)
                    {
                        var emp = ctx.Employes.FirstOrDefault(x => x.No == _noEmploye.Value);
                        if (emp == null)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Cet employé n'existe plus.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        CopierChamps(emp);
                        if (txtMotDePasse.Text.Length > 0)
                            emp.MotDePasse = Utilitaires.HasherMotDePasse(txtMotDePasse.Text);

                        ctx.SubmitChanges();
                        transaction.Commit();
                        MessageBox.Show("Employé modifié avec succès.", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        int prochainNo = ObtenirProchainNo(ctx);
                        var emp = new Employes
                        {
                            No = prochainNo,
                            NoTypeEmploye = Convert.ToInt32(cboTypeEmploye.SelectedValue),
                            MotDePasse = txtMotDePasse.Text.Length > 0
                                ? Utilitaires.HasherMotDePasse(txtMotDePasse.Text)
                                : "$2y$10$d5abPmWJTVlcmE00yE/FueDhrse.oSwnrvd5Q.cDVW7xaW8OTjWBO"
                        };

                        CopierChamps(emp);
                        ctx.Employes.InsertOnSubmit(emp);
                        ctx.SubmitChanges();
                        transaction.Commit();
                        MessageBox.Show($"Employé #{prochainNo} ajouté avec succès.", "Ajout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (ChangeConflictException)
                {
                    try { transaction.Rollback(); } catch { }

                    DialogResult rep = MessageBox.Show(
                        "Les données de cet employé ont été modifiées entre-temps.\nVoulez-vous recharger la fiche ?",
                        "Conflit d'accès",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (rep == DialogResult.Yes && _noEmploye.HasValue)
                        AfficherEmploye(_noEmploye.Value);
                }
                catch (Exception ex)
                {
                    try { transaction.Rollback(); } catch { }
                    MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Copie les valeurs validées du formulaire vers l'entité Employes
        private void CopierChamps(Employes emp)
        {
            emp.Nom = txtNom.Text.Trim();
            emp.Prenom = txtPrenom.Text.Trim();
            emp.Sexe = Convert.ToChar(cboSexe.SelectedValue);
            emp.Age = Utilitaires.CalculerAge(dtpNaissanceEmp.Value.Date, DateTime.Today);
            emp.NoCivique = (int)nudNoCivique.Value;
            emp.Rue = txtRue.Text.Trim();
            emp.Ville = txtVille.Text.Trim();
            emp.IdProvince = cboProvince.SelectedValue.ToString();
            emp.CodePostal = mtxtCodePostal.Text;
            emp.Telephone = mtxtTelephone.Text;
            emp.Cellulaire = mtxtCellulaire.Text.Length == 0 ? null : mtxtCellulaire.Text;
            emp.Courriel = txtCourriel.Text.Trim();
            emp.SalaireHoraire = nudSalaire.Value;
            emp.Remarque = (checkRemarque.Checked && !string.IsNullOrWhiteSpace(txtRemarque.Text))
                ? txtRemarque.Text.Trim()
                : null;
        }

        // Ferme la fiche sans enregistrer
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}