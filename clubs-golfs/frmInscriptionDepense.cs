using clubs_golfs.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmInscriptionDepense : Form
    {
        private int noUtilisateur;                // Variable initialisé après de l'authentification
        private List<int> typesEmployesAdmissibles = new List<int> { 1, 2, 3, 5, 6, 7 };
        private List<AbonnementAffichage> abonnementsDisponibles = new List<AbonnementAffichage>();
        DataClasses1DataContext dataContext = new DataClasses1DataContext();
        DemandeConfirmation composantDemandeConfirmation;

        public frmInscriptionDepense(int noUtilisateur)
        {
            InitializeComponent();
            this.noUtilisateur = noUtilisateur;
        }

        private void frmInscriptionDepense_Load(object sender, EventArgs e)
        {
            var employe = dataContext.Employes.First(u => u.No == noUtilisateur);
            var typeEmploye = employe.NoTypeEmploye;

            if (!typesEmployesAdmissibles.Contains(typeEmploye))
            {
                MessageBox.Show("Attention: Votre compte ne dispose pas des permissions nécessaires pour effectuer cette opération.");
                this.Close();
            }

            abonnementsDisponibles = obtenirAbonnements().ToList();
            var abonnements = abonnementsDisponibles;
            cbAbonnePrincipal.Items.Add("--Choisir un abonné--");
            cbAbonnePrincipal.SelectedIndex = 0;
            foreach(var abonnement in abonnements)
            {
                cbAbonnePrincipal.Items.Add($"{abonnement.NoAbonnement} ({abonnement.Abonne})");
            }

            cbTypeService.Items.AddRange(new object[]{ "Magasin Pro Shop", "Restaurant", "Leçon de golf" });
            cbTypeService.Enabled = false;
            gererTypeService(typeEmploye);


            checkRemarque.Checked = false;
            tbRemarque.Visible = false;
            btnInscrireDepense.Top -= tbRemarque.Size.Height + 20;          // Déplacement du bouton vers le haut pour s'approprier de l'espace du input de Remarque
            this.Height -= tbRemarque.Size.Height + 20;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkRemarque_CheckedChanged(object sender, EventArgs e)
        {
            if (checkRemarque.Checked)
            {
                tbRemarque.Visible = true;
                btnInscrireDepense.Top += tbRemarque.Size.Height + 20;
                this.Height += tbRemarque.Size.Height + 20;

            }
            else
            {
                tbRemarque.Visible = false;
                tbRemarque.Text = String.Empty;
                btnInscrireDepense.Top -= tbRemarque.Size.Height + 20;
                this.Height -= tbRemarque.Size.Height + 20;

            }
        }



        // Fonctions utilitaires
        private IQueryable<AbonnementAffichage> obtenirAbonnements()
        {
            var requete = (from abonnement in dataContext.Abonnements
                           join reabonnement in dataContext.Reabonnements
                               on abonnement.Id equals reabonnement.IdAbonnement
                           into abonnementsReabonnements
                           select new AbonnementAffichage
                           {
                               NoAbonnement = abonnement.Id,
                               Abonne = abonnement.Prenom + " " + abonnement.Nom,
                               Inscription = abonnement.DateAbonnement,
                               Renouvellement = abonnementsReabonnements.Max(r => (DateTime?)r.DateRenouvellement),
                               Active = (abonnement.DateAbonnement.Year == DateTime.Now.Year
                                      || abonnementsReabonnements.Any(r => r.DateRenouvellement.Year == DateTime.Now.Year)) ? "Oui" : "Non"
                           });

            return requete;
        }

        private void gererTypeService(int typeEmploye)
        {

            switch (typeEmploye)
            {
                case 1:
                case 2:
                case 3:
                    cbTypeService.Enabled = true;
                    break;
                case 5:
                    cbTypeService.SelectedIndex = 0;
                    break;
                case 6:
                    cbTypeService.SelectedIndex = 1;
                    break;
                case 7:
                    cbTypeService.SelectedIndex = 2;
                    break;

                default:
                    break;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnInscrireDepense_Click(object sender, EventArgs e)
        {
            // Validation: Tous les espaces du formulaire sont remplis ?
            if (cbAbonnePrincipal.SelectedIndex == 0 || cbTypeService.SelectedItem == null || inputMontant.Value == 0 || inputMontant.Value > 1000)
            {
                MessageBox.Show("Veuillez remplir tous les champs du formulaire avant d'inscrire une dépense", "Impossible d'effectuer cette opération");
                return;
            }

            // Extraction des données du formulaire
            string typeService = cbTypeService.SelectedItem.ToString();
            string idAbonnement = abonnementsDisponibles[cbAbonnePrincipal.SelectedIndex - 1].NoAbonnement;
            decimal montantDepense = inputMontant.Value;
            DateTime dateDepense = DateTime.Now;
            string remarque = checkRemarque.Checked ? tbRemarque.Text : null;
            string nomEmploye = dataContext.Employes
                .Where(em => em.No == noUtilisateur)
                .Select(em => em.Prenom + " " + em.Nom)
                .First();

            // Service existant ou nouveau (Sans encore insérer)
            var servicieExistant = dataContext.Services
                .FirstOrDefault(s => s.NoEmploye == noUtilisateur && s.TypeService == typeService);
            bool nouveauService = servicieExistant == null;
            int noService = nouveauService ? dataContext.Services.Count() + 1 : servicieExistant.No;

            // Confirmation
            string rem = string.IsNullOrEmpty(remarque) ? "Aucune" : remarque;
            string texteDepense = "Vérifiez la précision des données suivantes:\n\n" +
                $"Abonnément:  {idAbonnement}\n" +
                $"Date: {dateDepense}\n" +
                $"Montant: {montantDepense.ToString("0.00")} $\n" +
                $"Service: {typeService}\n" +
                $"Remarque: {rem}\n" +
                $"Offert par: {nomEmploye}";

            composantDemandeConfirmation = new DemandeConfirmation(texteDepense);
            composantDemandeConfirmation.ShowDialog();
            this.Show();

            if (!composantDemandeConfirmation.getReponse())
            {
                MessageBox.Show("Utilisateur souhaite annuler");
                return;
            }

            // Une seule transaction: service (si nouveau) + dépense
            try
            {
                if (nouveauService)
                {
                    //D'abord Services, car Depenses aura besoin
                    dataContext.Services.InsertOnSubmit(new Services
                    {
                        No = noService,
                        TypeService = typeService,
                        NoEmploye = noUtilisateur,
                        Remarque = null
                    });
                }

                dataContext.Depenses.InsertOnSubmit(new Depenses
                {
                    No = dataContext.Depenses.Count() + 1,
                    IdAbonnement = idAbonnement,
                    DateDepense = dateDepense,
                    Montant = montantDepense,
                    NoService = noService,
                    Remarque = remarque
                });

                dataContext.SubmitChanges();
                MessageBox.Show("Dépense ajoutée. Retour au menu principal en cours...");
                this.Close();
            }
            catch (Exception err)
            {
                MessageBox.Show($"Une erreur est survenue : {err.Message}");
            }
        }
    }
}
