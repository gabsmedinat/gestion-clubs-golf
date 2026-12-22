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
    public partial class frmMAJAbonne : Form
    {
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();
        Utilitaires utilitaires = new Utilitaires();
        public frmMAJAbonne()
        {
            InitializeComponent();
        }

        private void frmMAJAbonne_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            ChargerListeAbonnements();
            
            utilitaires.chargerProvinces(cboProvinceAP);
            utilitaires.ChargerTypesAbonnement(cboTypeAbonnement);
            Utilitaires.ChargerComboSexe(cboSexeAP);


        }

        private void ChargerListeAbonnements(string filtre = "")
        {
            var resultats = AbonnementHelper.RechercherAbonnements(filtre);

            cboAbonnement.DataSource = null;
            cboAbonnement.DisplayMember = "Affichage";
            cboAbonnement.ValueMember = "Id";
            cboAbonnement.DataSource = resultats;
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

        private void AfficherDetailsAbonnement(string idAbonnement)
        {
            var abonne = (from a in monDataContext.Abonnements
                          join t in monDataContext.TypesAbonnement on a.NoTypeAbonnement equals t.No
                          where a.Id == idAbonnement
                          select new
                          {
                              a.Id,
                              a.Nom,
                              a.Prenom,
                              a.Sexe,
                              a.DateNaissance,
                              a.DateAbonnement,
                              a.NoTypeAbonnement,
                              a.NoCivique,
                              a.Rue,
                              a.Ville,
                              a.IdProvince,
                              a.CodePostal,
                              a.Telephone,
                              a.Cellulaire,
                              a.Courriel,
                              TypeDesc = "#" + t.No + " - " + t.Description,
                              DernierReab = (from r in monDataContext.Reabonnements
                                             where r.IdAbonnement == a.Id
                                             orderby r.DateRenouvellement descending
                                             select (DateTime?)r.DateRenouvellement).FirstOrDefault()
                          }).FirstOrDefault();

            if (abonne == null)
            {
                return;
            }

            int age = Utilitaires.CalculerAge(abonne.DateNaissance, DateTime.Today);
            DateTime dateRef = Utilitaires.ObtenirDateReference(abonne.DateAbonnement, abonne.DernierReab);

            txtIdAbonnement.Text = abonne.Id;
            cboTypeAbonnement.SelectedValue = abonne.NoTypeAbonnement;
            txtDateAbonnement.Text = abonne.DateAbonnement.ToString("yyyy-MM-dd");
            txtNom.Text = abonne.Nom;
            txtPrenom.Text = abonne.Prenom;
            cboSexeAP.SelectedValue = abonne.Sexe;
            dtpNaissanceAP.Value = abonne.DateNaissance;
            nupNoCiviqueAP.Value = abonne.NoCivique;
            txtRueAP.Text = abonne.Rue;
            txtVilleAP.Text = abonne.Ville;
            cboProvinceAP.SelectedValue = abonne.IdProvince;
            mtxtCodePostal.Text = Utilitaires.FormaterCodePostal(abonne.CodePostal);
            mtxtTelephone.Text = Utilitaires.FormaterTelephone(abonne.Telephone);
            mtxtCellulaire.Text = string.IsNullOrWhiteSpace(abonne.Cellulaire) ? "" : Utilitaires.FormaterTelephone(abonne.Cellulaire);
            txtCourriel.Text = abonne.Courriel;

            Utilitaires.ChargerComboSexe(cboSexeCJ);
            AfficherConjoint(abonne.Id);
            AfficherEnfants(abonne.Id);
        }

        private void cboAbonnement_SelectedIndexChanged(object sender, EventArgs e)
        {
            errMAJAbonne.Clear();

            if (cboAbonnement.SelectedValue != null)
            {
                AfficherDetailsAbonnement(cboAbonnement.SelectedValue.ToString());
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            var AbonnementSelectionne = cboAbonnement.SelectedValue?.ToString();
            using (frmAbonnement frm = new frmAbonnement(AbonnementSelectionne))
            {
                frm.ShowDialog();
                AfficherDetailsAbonnement(AbonnementSelectionne);
            }
        }

        private void cboTypeAbonnement_SelectedIndexChanged(object sender, EventArgs e)
        {
            utilitaires.AppliquerCasSelonType(
                cboTypeAbonnement,
                grpConjoint,
                grpEnfants,
                dgEnfants,
                nudNbEnfants
            );
        }
        private void AfficherConjoint(string idAbonnement)
        {
            string idConjoint = idAbonnement.Substring(0, idAbonnement.Length - 1);

            var conjoint = monDataContext.Dependants
                .FirstOrDefault(d =>
                    d.Id == idConjoint + "F0" ||
                    d.Id == idConjoint + "H0");

            if (conjoint == null)
                return;

            cboSexeCJ.SelectedValue = conjoint.Sexe.ToString();
            //MessageBox.Show(cboSexeCJ.ValueMember);
            //MessageBox.Show(cboSexeCJ.Items.Count.ToString());
            //MessageBox.Show(conjoint.Sexe.ToString());
            //MessageBox.Show(cboSexeCJ.SelectedValue?.ToString() ?? "Aucune sélection");
            txtdConjoint.Text = conjoint.Id;
            txtNomCJ.Text = conjoint.Nom;
            txtPrenomCJ.Text = conjoint.Prenom;
            
            dtpNaissanceCJ.Value = conjoint.DateNaissance;
        }

        private void AfficherEnfants(string idAbonnement)
        {

            string baseId = idAbonnement.Substring(0, idAbonnement.Length - 1);

            var enfants = monDataContext.Dependants
                .Where(d => d.Id.StartsWith(baseId + "E"))
                .ToList();

            dgEnfants.DataSource = enfants;
            dgEnfants.Columns.Remove("Abonnements");
            dgEnfants.Columns.Remove("IdAbonnement");
        }

        private void SupprimerAbonne(string idAbonnement)
        {
            if (string.IsNullOrWhiteSpace(idAbonnement))
            {
                MessageBox.Show("Veuillez sélectionner un abonné.");
                return;
            }

            var abonne = monDataContext.Abonnements
                .FirstOrDefault(a => a.Id == idAbonnement);

            if (abonne == null)
            {
                MessageBox.Show("Abonné introuvable.");
                return;
            }

            // Vérifier les réabonnements
            var aDesReabonnements = monDataContext.Reabonnements
                .Any(r => r.IdAbonnement == idAbonnement);

            if (aDesReabonnements)
            {
                MessageBox.Show(
                    "Impossible de supprimer cet abonné, car il possède un historique de réabonnements.",
                    "Suppression impossible",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Récupérer ses dépendants
            var dependants = monDataContext.Dependants
                .Where(d => d.IdAbonnement == idAbonnement)
                .ToList();

            string message = $"Voulez-vous vraiment supprimer cet abonné ?\n\n" +
                             $"Nombre de dépendants : {dependants.Count}\n\n" +
                             "Cette opération est définitive.";

            if (MessageBox.Show(message, "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                != DialogResult.Yes)
            {
                return;
            }

            monDataContext.Dependants.DeleteAllOnSubmit(dependants);
            monDataContext.Abonnements.DeleteOnSubmit(abonne);

            monDataContext.SubmitChanges();
            ChargerListeAbonnements(txtRecherche.Text.Trim());

            MessageBox.Show("Abonné supprimé avec succès.");

            dgEnfants.DataSource = null;
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtIdAbonnement.Text))
            {
                MessageBox.Show("Veuillez sélectionner un abonné à supprimer.");
                return;
            }            
            SupprimerAbonne(txtIdAbonnement.Text);
        }
    }
}
