
using System;
using System.Linq;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmMenu : Form
    {
        private int noEmploye;
        private int typeEmploye;

        private DataClasses1DataContext monDataContext =
            new DataClasses1DataContext();

        frmGestionEmployes fg;
        frmPartieDeGolfJouee frmPartieJouee;
        frmInscriptionDepense frmInscrireDepense;
        frmAbonnement frmAbonnement;
        frmReabonnement frmReabonnement;
        frmMAJAbonne frmMAJAbonne;
        frmModifPrixDepensesAbonnement frmModifPrixDepensesAbonnement;
        frmStatistiques frmStatistiques;
        frmLstRapports frmRapports;

        public frmMenu(int noEmploye)
        {
            InitializeComponent();

            this.noEmploye = noEmploye;
        }
        private void btnStatistiques_Click(object sender, EventArgs e)
        {
            frmStatistiques = new frmStatistiques(noEmploye);
            this.Hide();
            frmStatistiques.ShowDialog();
            this.Show();
        }

        // Charger le type de l'employé connecté
        private void ChargerTypeEmploye()
        {
            var employe = monDataContext.Employes
                .FirstOrDefault(e => e.No == noEmploye);

            if (employe == null)
            {
                MessageBox.Show("Employé introuvable.");
                this.Close();
                return;
            }

            typeEmploye = employe.NoTypeEmploye;
        }

        // Gérer les accès selon le type d'employé
        private void AppliquerAutorisations()
        {
            // Gestion des employés : Administrateur et Direction
            btnGestionEmployes.Enabled =
                typeEmploye == 1 || typeEmploye == 2;

            // Inscription d'une partie de golf
            btnInscriptionPartieJouee.Enabled =
                typeEmploye == 1 ||
                typeEmploye == 3 ||
                typeEmploye == 4 ||
                typeEmploye == 5 ||
                typeEmploye == 6 ||
                typeEmploye == 7;

            // Inscription d'une dépense
            btnInscriptiondepense.Enabled =
                typeEmploye == 1 ||
                typeEmploye == 2 ||
                typeEmploye == 3 ||
                typeEmploye == 5 ||
                typeEmploye == 6 ||
                typeEmploye == 7;

            // Nouvel abonnement
            btnAbonnement.Enabled =
                typeEmploye == 1 ||
                typeEmploye == 3 ||
                typeEmploye == 4;

            // Réabonnement
            btnRéabonnement.Enabled =
                typeEmploye == 1 ||
                typeEmploye == 3 ||
                typeEmploye == 4;
        }

        // Chargement du menu
        private void frmMenu_Load(object sender, EventArgs e)
        {
            ChargerTypeEmploye();

            if (typeEmploye != 0)
            {
                AppliquerAutorisations();
            }
        }

        private void btnGestionEmployes_Click(object sender, EventArgs e)
        {
            fg = new frmGestionEmployes(noEmploye);
            this.Hide();
            fg.ShowDialog();
            this.Show();
        }

        private void btnInscriptionPartieJouee_Click(object sender, EventArgs e)
        {
            frmPartieJouee = new frmPartieDeGolfJouee(noEmploye);

            this.Hide();
            frmPartieJouee.ShowDialog();
            this.Show();
        }

        private void btnInscriptiondepense_Click(object sender, EventArgs e)
        {
            frmInscrireDepense = new frmInscriptionDepense(noEmploye);

            this.Hide();
            frmInscrireDepense.ShowDialog();
            this.Show();
        }

        private void btnDeconnexion_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSortie_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }

        private void btnAbonnement_Click(object sender, EventArgs e)
        {
            frmAbonnement = new frmAbonnement();

            this.Hide();
            frmAbonnement.ShowDialog();
            this.Show();
        }

        private void btnRéabonnement_Click(object sender, EventArgs e)
        {
            frmReabonnement = new frmReabonnement();

            this.Hide();
            frmReabonnement.ShowDialog();
            this.Show();
        }

        private void btnPrixDepenses_Click(object sender, EventArgs e)
        {
            frmModifPrixDepensesAbonnement = new frmModifPrixDepensesAbonnement();

            this.Hide();
            frmModifPrixDepensesAbonnement.ShowDialog();
            this.Show();
        }

        private void btnMiseAJourAbonnes_Click(object sender, EventArgs e)
        {
            frmMAJAbonne = new frmMAJAbonne();

            this.Hide();
            frmMAJAbonne.ShowDialog();
            this.Show();
        }

        private void btnRapports_Click(object sender, EventArgs e)
        {
            frmRapports = new frmLstRapports();
            this.Hide();
            frmRapports.ShowDialog();
            this.Show();
        }

        private void btnStatistiques_Click_1(object sender, EventArgs e)
        {
            frmStatistiques = new frmStatistiques(noEmploye);
            this.Hide();
            frmStatistiques.ShowDialog();
            this.Show();
        }

        private void btnRéabonnement_Click_1(object sender, EventArgs e)
        {
            frmReabonnement = new frmReabonnement();
            this.Hide();
            frmReabonnement.ShowDialog();
            this.Show();
        }
    }
}
