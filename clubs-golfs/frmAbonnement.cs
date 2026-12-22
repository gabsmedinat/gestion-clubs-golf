
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmAbonnement : Form
    {
        private int _hauteurFormInitiale;
        private int _hauteurGroupeInitiale;
        private bool _initialise = false;
        private string _idAbonnementAModifier = null;

        private readonly string regexPrenomNom = @"^[\p{L}]+(?:['\-][\p{L}]+)*(?:\s+[\p{L}]+(?:['\-][\p{L}]+)*)*$";
        private readonly string regexVille = @"^[\p{L}]+(?:-[\p{L}]+)*$";

        private DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        Utilitaires utilitaires = new Utilitaires();

        public frmAbonnement()
        {
            InitializeComponent();
            InitialiserEtatRemarque();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += frmAbonnement_Load;
            cboTypeAbonnement.SelectedIndexChanged += cboTypeAbonnement_SelectedIndexChanged;
            txtNomAP.TextChanged += txtNomAP_TextChanged;
            cboSexeCJ.SelectedIndexChanged += cboSexeConjoint_SelectedIndexChanged;
            nudNbEnfants.ValueChanged += nudNbEnfants_ValueChanged;
            btnAnnulerAbonnement.Click += btnAnnulerAbonnement_Click;
        }

        public frmAbonnement(string idAbonnement) : this()
        {
            _idAbonnementAModifier = idAbonnement;
        }

        private void frmAbonnement_Load(object sender, EventArgs e)
        {
            txtCourriel.MaxLength = 20;
            txtRueAP.MaxLength = 30;
            txtVilleAP.MaxLength = 20;
            txtNomAP.MaxLength = 50;
            txtPrenomAP.MaxLength = 50;
            txtNomCJ.MaxLength = 50;
            txtPrenomCJ.MaxLength = 50;
            tbRemarque.MaxLength = 100;

            utilitaires.ChargerTypesAbonnement(cboTypeAbonnement);
            utilitaires.chargerProvinces(cboProvince);
            Utilitaires.ChargerComboSexe(cboSexeAP);
            Utilitaires.ChargerComboSexe(cboSexeCJ);

            if (!string.IsNullOrWhiteSpace(_idAbonnementAModifier))
            {
                ChargerAbonnementAModifier();
                txtIdAbonnement.ReadOnly = true;
                dtpAbonnement.Enabled = false;
                btnEnregistrerAbonnement.Text = "Enregistrer les modifications";
            }
            else
            {
                dtpAbonnement.Value = DateTime.Today;
                AppliquerCasSelonType();
                ActualiserIdsEnApercu();
            }
        }

        private void InitialiserEtatRemarque()
        {
            _hauteurFormInitiale = this.Height;
            _hauteurGroupeInitiale = grpAbonnePrincipal.Height;
            _initialise = true;

            checkRemarque.Checked = false;
            tbRemarque.Visible = false;
            tbRemarque.Text = string.Empty;
        }

        private void checkRemarque_CheckedChanged(object sender, EventArgs e)
        {
            if (!_initialise)
                return;

            int delta = tbRemarque.Height + 20;

            if (checkRemarque.Checked)
            {
                tbRemarque.Visible = true;
                grpAbonnePrincipal.Height = _hauteurGroupeInitiale + delta;
                this.Height = _hauteurFormInitiale + delta;
            }
            else
            {
                tbRemarque.Visible = false;
                tbRemarque.Text = string.Empty;
                grpAbonnePrincipal.Height = _hauteurGroupeInitiale;
                this.Height = _hauteurFormInitiale;
            }
        }

        private string NettoyerTelephone(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte))
                return string.Empty;

            return new string(texte.Where(char.IsDigit).ToArray());
        }

        private string NettoyerCodePostal(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte))
                return string.Empty;

            return new string(texte.Where(char.IsLetterOrDigit).ToArray()).ToUpper();
        }

        private bool CourrielValide(string courriel)
        {
            if (string.IsNullOrWhiteSpace(courriel))
                return false;

            try
            {
                var adresse = new MailAddress(courriel.Trim());
                return adresse.Address == courriel.Trim();
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private bool TryObtenirNoType(out int noType)
        {
            noType = 0;

            if (cboTypeAbonnement.SelectedValue == null)
                return false;

            if (cboTypeAbonnement.SelectedValue is int valInt)
            {
                noType = valInt;
                return true;
            }

            return int.TryParse(cboTypeAbonnement.SelectedValue.ToString(), out noType);
        }

        private char ConvertirSexeChar(string valeurSexe)
        {
            string clean = valeurSexe.Trim().ToUpper();

            if (clean == "F" || clean == "FEMME")
                return 'F';

            return 'H';
        }

        private void AppliquerCasSelonType()
        {
            if (!TryObtenirNoType(out int noType))
                return;

            var typeSelectionne = (from t in monDataContext.TypesAbonnement
                                   where t.No == noType
                                   select t).FirstOrDefault();

            if (typeSelectionne == null)
                return;

            bool afficherConjoint = typeSelectionne.No >= 3;
            bool afficherEnfants = typeSelectionne.No >= 4;

            grpConjoint.Visible = afficherConjoint;
            grpConjoint.Enabled = afficherConjoint;

            grpEnfants.Visible = afficherEnfants;
            grpEnfants.Enabled = afficherEnfants;

            if (!afficherEnfants)
            {
                dgEnfants.Rows.Clear();
                return;
            }

            if (typeSelectionne.No == 4)
            {
                nudNbEnfants.Minimum = 1;
                nudNbEnfants.Maximum = 1;
                nudNbEnfants.Value = 1;
                nudNbEnfants.Enabled = false;
            }
            else if (typeSelectionne.No == 5)
            {
                nudNbEnfants.Minimum = 2;
                nudNbEnfants.Maximum = 2;
                nudNbEnfants.Value = 2;
                nudNbEnfants.Enabled = false;
            }
            else if (typeSelectionne.No == 6)
            {
                nudNbEnfants.Minimum = 3;
                nudNbEnfants.Maximum = 9;

                if (nudNbEnfants.Value < 3)
                    nudNbEnfants.Value = 3;

                nudNbEnfants.Enabled = true;
            }

            SynchroniserLignesEnfants((int)nudNbEnfants.Value);
        }

        private void ActualiserIdsEnApercu()
        {
            if (!string.IsNullOrWhiteSpace(_idAbonnementAModifier))
                return;

            string nom = txtNomAP.Text.Trim();
            int lien = ObtenirProchainLien(monDataContext);

            txtIdAbonnement.Text = string.IsNullOrEmpty(nom)
                ? string.Empty
                : GenererIdPrincipal(nom, lien);

            if (grpConjoint.Visible && cboSexeCJ.SelectedValue != null && !string.IsNullOrEmpty(nom))
            {
                string sexeConj = ConvertirSexeChar(cboSexeCJ.SelectedValue.ToString()).ToString();
                txtApercuIdConjoint.Text = GenererIdConjoint(nom, lien, sexeConj);
            }
            else
            {
                txtApercuIdConjoint.Text = string.Empty;
            }
            if (grpEnfants.Visible && dgEnfants.Columns.Contains("colId"))
            {
                string idPrincipal = txtIdAbonnement.Text.Trim();

                // Retirer le P final de l'identifiant principal
                if (idPrincipal.EndsWith("P"))
                {
                    string debutId = idPrincipal.Substring(0, idPrincipal.Length - 1);

                    for (int i = 0; i < dgEnfants.Rows.Count; i++)
                    {
                        dgEnfants.Rows[i].Cells["colId"].Value =
                            $"{debutId}E{i + 1}";
                    }
                }
            }
        }

        private string GenererIdPrincipal(string nomFamille, int lien)
        {
            return $"{nomFamille.Trim()}{lien}P";
        }

        private string GenererIdConjoint(string nomFamillePrincipal, int lien, string sexeConjoint)
        {
            char sexeChar = ConvertirSexeChar(sexeConjoint);
            return $"{nomFamillePrincipal.Trim()}{lien}{sexeChar}0";
        }

        private string GenererIdEnfant(string nomFamilleEnfant, int lien, int numeroEnfant)
        {
            return $"{nomFamilleEnfant.Trim()}{lien}E{numeroEnfant}";
        }

        private int ObtenirProchainLien(DataClasses1DataContext ctx)
        {
            var ids = (from a in ctx.Abonnements
                       select a.Id).ToList();

            int maxLien = 0;

            foreach (string id in ids)
            {
                if (string.IsNullOrWhiteSpace(id))
                    continue;

                int indexP = id.LastIndexOf('P');

                if (indexP <= 0)
                    continue;

                string avantP = id.Substring(0, indexP);

                int i = avantP.Length - 1;

                while (i >= 0 && char.IsDigit(avantP[i]))
                {
                    i--;
                }

                string chiffres = avantP.Substring(i + 1);

                if (int.TryParse(chiffres, out int lien) && lien > maxLien)
                {
                    maxLien = lien;
                }
            }

            return maxLien + 1;
        }

        private void cboTypeAbonnement_SelectedIndexChanged(object sender, EventArgs e)
        {
            AppliquerCasSelonType();
            ActualiserIdsEnApercu();
        }

        private void txtNomAP_TextChanged(object sender, EventArgs e)
        {
            ActualiserIdsEnApercu();
        }

        private void cboSexeConjoint_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualiserIdsEnApercu();
        }

        private void nudNbEnfants_ValueChanged(object sender, EventArgs e)
        {
            if (grpEnfants.Visible && grpEnfants.Enabled)
            {
                SynchroniserLignesEnfants((int)nudNbEnfants.Value);
            }
        }

        private void SynchroniserLignesEnfants(int nombreCible)
        {
            if (dgEnfants.Columns.Count == 0)
                return;

            while (dgEnfants.Rows.Count < nombreCible)
            {
                int numEnfant = dgEnfants.Rows.Count + 1;

                int idx = dgEnfants.Rows.Add(
                    $"E{numEnfant}",
                    "",
                    "",
                    "H",
                    DateTime.Today.AddYears(-10).ToString("yyyy-MM-dd"),
                    ""
                );

                if (dgEnfants.Columns.Contains("colSexe"))
                {
                    dgEnfants.Rows[idx].Cells["colSexe"].Value = "H";
                }
            }

            while (dgEnfants.Rows.Count > nombreCible)
            {
                dgEnfants.Rows.RemoveAt(dgEnfants.Rows.Count - 1);
            }

            ActualiserIdsEnApercu();
        }

        private bool ValiderFormulaire()
        {
            errAbonnement.Clear();
            bool estValide = true;

            if (dgEnfants.IsCurrentCellInEditMode)
            {
                dgEnfants.EndEdit();
            }

            if (!TryObtenirNoType(out int noType))
            {
                errAbonnement.SetError(cboTypeAbonnement, "Veuillez sélectionner un type d'abonnement.");
                return false;
            }

            // Vérification du sexe de l'abonné principal
            if (cboSexeAP.SelectedValue == null)
            {
                errAbonnement.SetError(cboSexeAP, "Le sexe de l'abonné principal est obligatoire.");
                estValide = false;
            }
            else
            {
                string sexeAP = cboSexeAP.SelectedValue.ToString().Trim().ToUpper();

                if (sexeAP != "H" && sexeAP != "F" &&
                    sexeAP != "HOMME" && sexeAP != "FEMME")
                {
                    errAbonnement.SetError(cboSexeAP, "Veuillez sélectionner un sexe valide.");
                    estValide = false;
                }
            }

            string nomAP = txtNomAP.Text.Trim();

            if (string.IsNullOrWhiteSpace(nomAP))
            {
                errAbonnement.SetError(txtNomAP, "Le nom de l'abonné principal est obligatoire.");
                estValide = false;
            }
            else if (!Regex.IsMatch(nomAP, regexPrenomNom))
            {
                errAbonnement.SetError(txtNomAP, "Le nom ne doit contenir que des lettres avec ou sans un tiret.");
                estValide = false;
            }

            string prenomAP = txtPrenomAP.Text.Trim();

            if (string.IsNullOrWhiteSpace(prenomAP))
            {
                errAbonnement.SetError(txtPrenomAP, "Le prénom de l'abonné principal est obligatoire.");
                estValide = false;
            }
            else if (!Regex.IsMatch(prenomAP, regexPrenomNom))
            {
                errAbonnement.SetError(txtPrenomAP, "Le prénom ne doit contenir que des lettres avec ou sans un tiret.");
                estValide = false;
            }

            int ageAP = Utilitaires.CalculerAge(dtpNaissanceAP.Value.Date, DateTime.Today);

            if (dtpNaissanceAP.Value.Date > DateTime.Today || ageAP < 18)
            {
                errAbonnement.SetError(dtpNaissanceAP, "L'abonné principal doit avoir au moins 18 ans.");
                estValide = false;
            }
            else if (noType == 2 && ageAP < 60)
            {
                errAbonnement.SetError(dtpNaissanceAP, "L'abonnement Âge d'or (#2) exige au moins 60 ans.");
                estValide = false;
            }

            if (string.IsNullOrWhiteSpace(txtRueAP.Text))
            {
                errAbonnement.SetError(txtRueAP, "La rue est obligatoire.");
                estValide = false;
            }
            else if (txtRueAP.Text.Trim().Length > 30)
            {
                errAbonnement.SetError(txtRueAP, "La rue ne peut pas dépasser 30 caractères.");
                estValide = false;
            }

            string villeAP = txtVilleAP.Text.Trim();

            if (string.IsNullOrWhiteSpace(villeAP))
            {
                errAbonnement.SetError(txtVilleAP, "La ville est obligatoire.");
                estValide = false;
            }
            else if (villeAP.Length > 20)
            {
                errAbonnement.SetError(txtVilleAP, "La ville ne peut pas dépasser 20 caractères.");
                estValide = false;
            }
            else if (!Regex.IsMatch(villeAP, regexVille))
            {
                errAbonnement.SetError(txtVilleAP, "La ville ne doit contenir que des lettres avec ou sans un tiret.");
                estValide = false;
            }

            if (cboProvince.SelectedValue == null)
            {
                errAbonnement.SetError(cboProvince, "La province est obligatoire.");
                estValide = false;
            }

            string codePostalNettoye = NettoyerCodePostal(mtxtCodePostal.Text);

            if (codePostalNettoye.Length != 6)
            {
                errAbonnement.SetError(mtxtCodePostal, "Le code postal doit contenir 6 caractères (ex. H8C 1Y6).");
                estValide = false;
            }
            else
            {
                errAbonnement.SetError(mtxtCodePostal, string.Empty);
            }

            string telephoneNettoye = NettoyerTelephone(mtxtTelephone.Text);

            if (telephoneNettoye.Length != 10)
            {
                errAbonnement.SetError(mtxtTelephone, "Le numéro de téléphone doit contenir 10 chiffres.");
                estValide = false;
            }
            else
            {
                errAbonnement.SetError(mtxtTelephone, string.Empty);
            }

            string cellulaireNettoye = NettoyerTelephone(mtxtCellulaire.Text);

            if (!string.IsNullOrEmpty(cellulaireNettoye) && cellulaireNettoye.Length != 10)
            {
                errAbonnement.SetError(mtxtCellulaire, "Le cellulaire doit contenir 10 chiffres.");
                estValide = false;
            }
            else
            {
                errAbonnement.SetError(mtxtCellulaire, string.Empty);
            }

            string courriel = txtCourriel.Text.Trim();

            if (string.IsNullOrWhiteSpace(courriel))
            {
                errAbonnement.SetError(txtCourriel, "Le courriel est obligatoire.");
                estValide = false;
            }
            else if (courriel.Length > 20)
            {
                errAbonnement.SetError(txtCourriel, "Le courriel ne peut pas dépasser 20 caractères.");
                estValide = false;
            }
            else if (!CourrielValide(courriel))
            {
                errAbonnement.SetError(txtCourriel, "Le format du courriel est invalide.");
                estValide = false;
            }
            else
            {
                errAbonnement.SetError(txtCourriel, string.Empty);
            }

            if (grpConjoint.Visible)
            {
                string nomCJ = txtNomCJ.Text.Trim();

                if (string.IsNullOrWhiteSpace(nomCJ))
                {
                    errAbonnement.SetError(txtNomCJ, "Le nom du conjoint est obligatoire.");
                    estValide = false;
                }
                else if (!Regex.IsMatch(nomCJ, regexPrenomNom))
                {
                    errAbonnement.SetError(txtNomCJ, "Le nom du/de la conjoint(e) ne doit contenir que des lettres avec ou sans un tiret.");
                    estValide = false;
                }

                string prenomCJ = txtPrenomCJ.Text.Trim();

                if (string.IsNullOrWhiteSpace(prenomCJ))
                {
                    errAbonnement.SetError(txtPrenomCJ, "Le prénom du conjoint est obligatoire.");
                    estValide = false;
                }
                else if (!Regex.IsMatch(prenomCJ, regexPrenomNom))
                {
                    errAbonnement.SetError(txtPrenomCJ, "Le prénom du/de la conjoint(e) ne doit contenir que des lettres avec ou sans un tiret.");
                    estValide = false;
                }

                if (cboSexeCJ.SelectedValue == null)
                {
                    errAbonnement.SetError(cboSexeCJ, "Le sexe du conjoint est obligatoire.");
                    estValide = false;
                }

                int ageCJ = Utilitaires.CalculerAge(dtpNaissanceCJ.Value.Date, DateTime.Today);

                if (dtpNaissanceCJ.Value.Date > DateTime.Today || ageCJ < 18)
                {
                    errAbonnement.SetError(dtpNaissanceCJ, "Le conjoint doit avoir au moins 18 ans.");
                    estValide = false;
                }
            }

            if (grpEnfants.Visible)
            {
                int nbAttendu = (int)nudNbEnfants.Value;

                if (dgEnfants.Rows.Count != nbAttendu)
                {
                    errAbonnement.SetError(dgEnfants, $"Le nombre de lignes ({dgEnfants.Rows.Count}) ne correspond pas au nombre d'enfants ({nbAttendu}).");
                    estValide = false;
                }

                for (int i = 0; i < dgEnfants.Rows.Count; i++)
                {
                    var row = dgEnfants.Rows[i];
                    int numEnfant = i + 1;

                    string nomEnfant = row.Cells["colNom"]?.Value?.ToString()?.Trim() ?? string.Empty;
                    string prenomEnfant = row.Cells["colPrenom"]?.Value?.ToString()?.Trim() ?? string.Empty;
                    string sexeEnfant = row.Cells["colSexe"]?.Value?.ToString()?.Trim().ToUpper() ?? string.Empty;
                    string dateTexte = row.Cells["colDateNaissance"]?.Value?.ToString()?.Trim() ?? string.Empty;

                    if (string.IsNullOrWhiteSpace(nomEnfant))
                    {
                        row.Cells["colNom"].ErrorText = $"Nom requis pour l'enfant #{numEnfant}.";
                        estValide = false;
                    }
                    else
                    {
                        row.Cells["colNom"].ErrorText = string.Empty;
                    }

                    if (string.IsNullOrWhiteSpace(prenomEnfant))
                    {
                        row.Cells["colPrenom"].ErrorText = $"Prénom requis pour l'enfant #{numEnfant}.";
                        estValide = false;
                    }
                    else
                    {
                        row.Cells["colPrenom"].ErrorText = string.Empty;
                    }

                    // Vérification du sexe de chaque enfant
                    if (sexeEnfant != "H" && sexeEnfant != "F")
                    {
                        row.Cells["colSexe"].ErrorText = "Le sexe doit être H ou F.";
                        estValide = false;
                    }
                    else
                    {
                        row.Cells["colSexe"].ErrorText = string.Empty;
                    }

                    if (!DateTime.TryParse(dateTexte, out DateTime dateNaissanceEnfant))
                    {
                        row.Cells["colDateNaissance"].ErrorText = "Date invalide (ex. AAAA-MM-JJ).";
                        estValide = false;
                    }
                    else
                    {
                        int ageEnfant = Utilitaires.CalculerAge(dateNaissanceEnfant.Date, DateTime.Today);

                        if (ageEnfant <= 0 || ageEnfant >= 18)
                        {
                            row.Cells["colDateNaissance"].ErrorText = "L'âge doit être supérieur à 0 et inférieur à 18 ans.";
                            estValide = false;
                        }
                        else
                        {
                            row.Cells["colDateNaissance"].ErrorText = string.Empty;
                        }
                    }
                }
            }

            if (!estValide)
            {
                errAbonnement.SetError(btnEnregistrerAbonnement, "Corrigez les champs en erreur avant d'enregistrer.");

                MessageBox.Show(
                    "Veuillez corriger les champs signalés avant d'enregistrer l'abonnement.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            return estValide;
        }

        private void btnEnregistrerAbonnement_Click(object sender, EventArgs e)
        {
            if (!ValiderFormulaire())
                return;

            EnregistrerAbonnement();
        }

        private void EnregistrerAbonnement()
        {
            if (!TryObtenirNoType(out int noType))
            {
                MessageBox.Show("Type d'abonnement invalide.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (var ctx = new DataClasses1DataContext())
            {
                ctx.Connection.Open();

                using (var transaction = ctx.Connection.BeginTransaction())
                {
                    ctx.Transaction = transaction;

                    try
                    {
                        bool modeModification = !string.IsNullOrWhiteSpace(_idAbonnementAModifier);

                        Abonnements abonnement;
                        string idAbonnement;
                        int lien;

                        if (modeModification)
                        {
                            abonnement = ctx.Abonnements
                                .FirstOrDefault(a => a.Id == _idAbonnementAModifier);

                            if (abonnement == null)
                            {
                                transaction.Rollback();

                                MessageBox.Show("L'abonnement à modifier est introuvable.",
                                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            idAbonnement = abonnement.Id;
                            lien = ExtraireLien(idAbonnement);
                        }
                        else
                        {
                            lien = ObtenirProchainLien(ctx);
                            idAbonnement = GenererIdPrincipal(txtNomAP.Text.Trim(), lien);

                            while (ctx.Abonnements.Any(a => a.Id == idAbonnement))
                            {
                                lien++;
                                idAbonnement = GenererIdPrincipal(txtNomAP.Text.Trim(), lien);
                            }

                            abonnement = new Abonnements
                            {
                                Id = idAbonnement,
                                DateAbonnement = DateTime.Today
                            };

                            ctx.Abonnements.InsertOnSubmit(abonnement);
                        }

                        abonnement.NoTypeAbonnement = noType;
                        abonnement.Nom = txtNomAP.Text.Trim();
                        abonnement.Prenom = txtPrenomAP.Text.Trim();
                        abonnement.Sexe = ConvertirSexeChar(cboSexeAP.SelectedValue.ToString()).ToString();
                        abonnement.DateNaissance = dtpNaissanceAP.Value.Date;
                        abonnement.NoCivique = (int)nupNoCiviqueAP.Value;
                        abonnement.Rue = txtRueAP.Text.Trim();
                        abonnement.Ville = txtVilleAP.Text.Trim();
                        abonnement.IdProvince = cboProvince.SelectedValue.ToString();
                        abonnement.CodePostal = NettoyerCodePostal(mtxtCodePostal.Text);
                        abonnement.Telephone = NettoyerTelephone(mtxtTelephone.Text);

                        string cellulaire = NettoyerTelephone(mtxtCellulaire.Text);
                        abonnement.Cellulaire = string.IsNullOrEmpty(cellulaire) ? null : cellulaire;

                        abonnement.Courriel = txtCourriel.Text.Trim();

                        abonnement.Remarque = checkRemarque.Checked &&
                            !string.IsNullOrWhiteSpace(tbRemarque.Text)
                            ? tbRemarque.Text.Trim() : null;

                        var dependantsExistants = ctx.Dependants
                            .Where(d => d.IdAbonnement == idAbonnement).ToList();

                        var conjointExistant = dependantsExistants.FirstOrDefault(d =>
                            d.Id.EndsWith("H0") || d.Id.EndsWith("F0"));

                        if (grpConjoint.Visible && noType >= 3)
                        {
                            char sexeConjoint = ConvertirSexeChar(cboSexeCJ.SelectedValue.ToString());

                            string nouvelIdConjoint = GenererIdConjoint(
                                abonnement.Nom,
                                lien,
                                sexeConjoint.ToString());

                            // Si le sexe change, l'identifiant du conjoint change aussi.
                            // On remplace alors l'ancien enregistrement.
                            if (conjointExistant != null &&
                                conjointExistant.Id != nouvelIdConjoint)
                            {
                                ctx.Dependants.DeleteOnSubmit(conjointExistant);
                                conjointExistant = null;
                            }

                            if (conjointExistant == null)
                            {
                                conjointExistant = new Dependants
                                {
                                    Id = nouvelIdConjoint,
                                    IdAbonnement = idAbonnement
                                };

                                ctx.Dependants.InsertOnSubmit(conjointExistant);
                            }

                            conjointExistant.Nom = txtNomCJ.Text.Trim();
                            conjointExistant.Prenom = txtPrenomCJ.Text.Trim();
                            conjointExistant.Sexe = sexeConjoint;
                            conjointExistant.DateNaissance = dtpNaissanceCJ.Value.Date;
                            conjointExistant.Remarque = string.IsNullOrWhiteSpace(txtRqCJ.Text)
                                ? null : txtRqCJ.Text.Trim();
                        }
                        else if (conjointExistant != null)
                        {
                            ctx.Dependants.DeleteOnSubmit(conjointExistant);
                        }

                        var enfantsExistants = dependantsExistants
                            .Where(d => d.Id != null && Regex.IsMatch(d.Id, @"E\d+$"))
                            .OrderBy(d =>
                            {
                                Match m = Regex.Match(d.Id, @"E(\d+)$");
                                return m.Success ? int.Parse(m.Groups[1].Value) : 0;
                            }).ToList();

                        int nombreEnfants = grpEnfants.Visible && noType >= 4
                            ? dgEnfants.Rows.Count : 0;

                        for (int i = 0; i < nombreEnfants; i++)
                        {
                            DataGridViewRow row = dgEnfants.Rows[i];
                            Dependants enfant;

                            if (i < enfantsExistants.Count)
                            {
                                enfant = enfantsExistants[i];
                            }
                            else
                            {
                                string nomFamilleEnfant = row.Cells["colNom"].Value.ToString().Trim();

                                enfant = new Dependants
                                {
                                    Id = GenererIdEnfant(nomFamilleEnfant, lien, i + 1),
                                    IdAbonnement = idAbonnement
                                };

                                ctx.Dependants.InsertOnSubmit(enfant);
                            }

                            enfant.Nom = row.Cells["colNom"].Value.ToString().Trim();
                            enfant.Prenom = row.Cells["colPrenom"].Value.ToString().Trim();
                            enfant.Sexe = ConvertirSexeChar(row.Cells["colSexe"].Value?.ToString());
                            enfant.DateNaissance = DateTime.Parse(
                                row.Cells["colDateNaissance"].Value.ToString()).Date;

                            string remarqueEnfant = row.Cells["colRemarque"].Value?.ToString()?.Trim();

                            enfant.Remarque = string.IsNullOrWhiteSpace(remarqueEnfant)
                                ? null : remarqueEnfant;
                        }

                        // Supprimer les enfants retirés lors du passage à un forfait moins familial.
                        for (int i = nombreEnfants; i < enfantsExistants.Count; i++)
                        {
                            ctx.Dependants.DeleteOnSubmit(enfantsExistants[i]);
                        }

                        ctx.SubmitChanges();

                        transaction.Commit();

                        MessageBox.Show(
                            modeModification
                                ? "L'abonnement a été modifié avec succès."
                                : $"Abonnement enregistré avec succès !\nIdentifiant principal : {idAbonnement}",
                            "Confirmation",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // La transaction peut déjà être terminée.
                        }

                        MessageBox.Show(
                            $"Erreur lors de l'enregistrement en base de données :\n{ex.Message}",
                            "Erreur d'enregistrement",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private int ExtraireLien(string idAbonnement)
        {
            Match match = Regex.Match(idAbonnement ?? string.Empty, @"(\d+)P$");

            return match.Success
                ? int.Parse(match.Groups[1].Value)
                : ObtenirProchainLien(monDataContext);
        }

        private void ChargerAbonnementAModifier()
        {
            using (var ctx = new DataClasses1DataContext())
            {
                var abonnement = ctx.Abonnements
                    .FirstOrDefault(a => a.Id == _idAbonnementAModifier);

                if (abonnement == null)
                {
                    MessageBox.Show("L'abonnement demandé est introuvable.",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    Close();
                    return;
                }

                txtIdAbonnement.Text = abonnement.Id;
                dtpAbonnement.Value = abonnement.DateAbonnement;
                cboTypeAbonnement.SelectedValue = abonnement.NoTypeAbonnement;

                txtNomAP.Text = abonnement.Nom;
                txtPrenomAP.Text = abonnement.Prenom;
                cboSexeAP.SelectedValue = abonnement.Sexe;
                dtpNaissanceAP.Value = abonnement.DateNaissance;

                nupNoCiviqueAP.Value = Math.Min(nupNoCiviqueAP.Maximum,
                    Math.Max(nupNoCiviqueAP.Minimum, abonnement.NoCivique));

                txtRueAP.Text = abonnement.Rue;
                txtVilleAP.Text = abonnement.Ville;
                cboProvince.SelectedValue = abonnement.IdProvince;
                mtxtCodePostal.Text = abonnement.CodePostal;
                mtxtTelephone.Text = abonnement.Telephone;
                mtxtCellulaire.Text = abonnement.Cellulaire ?? string.Empty;
                txtCourriel.Text = abonnement.Courriel;

                checkRemarque.Checked = !string.IsNullOrWhiteSpace(abonnement.Remarque);
                tbRemarque.Text = abonnement.Remarque ?? string.Empty;

                AppliquerCasSelonType();

                var dependants = ctx.Dependants
                    .Where(d => d.IdAbonnement == abonnement.Id).ToList();

                var conjoint = dependants.FirstOrDefault(d =>
                    d.Id.EndsWith("H0") || d.Id.EndsWith("F0"));

                if (conjoint != null)
                {
                    txtNomCJ.Text = conjoint.Nom;
                    txtPrenomCJ.Text = conjoint.Prenom;
                    cboSexeCJ.SelectedValue = conjoint.Sexe.ToString();
                    dtpNaissanceCJ.Value = conjoint.DateNaissance;
                    txtRqCJ.Text = conjoint.Remarque ?? string.Empty;
                }

                var enfants = dependants
                    .Where(d => d.Id != null && Regex.IsMatch(d.Id, @"E\d+$"))
                    .OrderBy(d =>
                    {
                        Match m = Regex.Match(d.Id, @"E(\d+)$");
                        return m.Success ? int.Parse(m.Groups[1].Value) : 0;
                    }).ToList();

                if (grpEnfants.Visible)
                {
                    if (enfants.Count > 0)
                    {
                        if (nudNbEnfants.Enabled)
                        {
                            nudNbEnfants.Value = Math.Min(nudNbEnfants.Maximum,
                                Math.Max(nudNbEnfants.Minimum, enfants.Count));
                        }

                        dgEnfants.Rows.Clear();

                        foreach (var enfant in enfants)
                        {
                            dgEnfants.Rows.Add(
                                enfant.Id,
                                enfant.Nom,
                                enfant.Prenom,
                                enfant.Sexe.ToString(),
                                enfant.DateNaissance.ToString("yyyy-MM-dd"),
                                enfant.Remarque ?? string.Empty);
                        }
                    }
                }
            }
        }

        private void btnAnnulerAbonnement_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCourriel_Validating(object sender, CancelEventArgs e)
        {
            string courriel = txtCourriel.Text.Trim();

            if (!string.IsNullOrWhiteSpace(courriel))
            {
                if (courriel.Length > 20)
                {
                    errAbonnement.SetError(txtCourriel, "Le courriel ne peut pas dépasser 20 caractères.");
                }
                else if (!CourrielValide(courriel))
                {
                    errAbonnement.SetError(txtCourriel, "Courriel invalide.");
                }
                else
                {
                    errAbonnement.SetError(txtCourriel, string.Empty);
                }
            }
            else
            {
                errAbonnement.SetError(txtCourriel, string.Empty);
            }
        }

        private void txtNomAP_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomAP.Text))
            {
                errAbonnement.SetError(txtNomAP, "Le nom de l'abonné principal est obligatoire.");
            }
            else if (!Regex.IsMatch(txtNomAP.Text.Trim(), regexPrenomNom))
            {
                errAbonnement.SetError(txtNomAP, "Le nom ne doit contenir que des lettres avec ou sans un tiret.");
            }
            else
            {
                errAbonnement.SetError(txtNomAP, string.Empty);
            }
        }

        private void txtPrenomAP_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrenomAP.Text))
            {
                errAbonnement.SetError(txtPrenomAP, "Le prénom de l'abonné principal est obligatoire.");
            }
            else if (!Regex.IsMatch(txtPrenomAP.Text.Trim(), regexPrenomNom))
            {
                errAbonnement.SetError(txtPrenomAP, "Le prénom ne doit contenir que des lettres avec ou sans un tiret.");
            }
            else
            {
                errAbonnement.SetError(txtPrenomAP, string.Empty);
            }
        }

        private void dtpNaissanceAP_Validating(object sender, CancelEventArgs e)
        {
            int ageAP = Utilitaires.CalculerAge(dtpNaissanceAP.Value.Date, DateTime.Today);
            TryObtenirNoType(out int noType);

            if (dtpNaissanceAP.Value.Date > DateTime.Today || ageAP < 18)
            {
                errAbonnement.SetError(dtpNaissanceAP, "L'abonné principal doit avoir au moins 18 ans.");
            }
            else if (noType == 2 && ageAP < 60)
            {
                errAbonnement.SetError(dtpNaissanceAP, "L'abonnement Âge d'or (#2) exige au moins 60 ans.");
            }
            else
            {
                errAbonnement.SetError(dtpNaissanceAP, string.Empty);
            }
        }

        private void txtNomCJ_Validating(object sender, CancelEventArgs e)
        {
            if (!grpConjoint.Visible)
            {
                errAbonnement.SetError(txtNomCJ, string.Empty);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNomCJ.Text))
            {
                errAbonnement.SetError(txtNomCJ, "Le nom du/de la conjoint(e) est obligatoire.");
            }
            else if (!Regex.IsMatch(txtNomCJ.Text.Trim(), regexPrenomNom))
            {
                errAbonnement.SetError(txtNomCJ, "Le nom du/de la conjoint(e) ne doit contenir que des lettres avec ou sans un tiret.");
            }
            else
            {
                errAbonnement.SetError(txtNomCJ, string.Empty);
            }
        }

        private void txtVilleAP_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVilleAP.Text))
            {
                errAbonnement.SetError(txtVilleAP, "La ville de l'abonné principal est obligatoire.");
            }
            else if (!Regex.IsMatch(txtVilleAP.Text.Trim(), regexVille))
            {
                errAbonnement.SetError(txtVilleAP, "La ville ne doit contenir que des lettres avec ou sans un tiret.");
            }
            else
            {
                errAbonnement.SetError(txtVilleAP, string.Empty);
            }
        }

        private void btnQuitterAbonnement_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
