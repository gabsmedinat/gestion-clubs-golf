using System;
using System.Linq;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmAuthentification : Form
    {
        private frmMenu frM;

        public frmAuthentification()
        {
            InitializeComponent();
            KeyPreview = true;   // nécessaire pour que frmAuthentification_KeyDown reçoive la touche Entrée
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            int noEmploye = (int)nupEmploye.Value;

            // Pas de Trim : un mot de passe peut contenir des espaces
            string motDePasse = txtBoxMDPasse.Text;

            int noTrouve;
            bool connexionValide;

            // Nouveau contexte à chaque tentative : on lit toujours les données à jour de la BDD
            using (var ctx = new DataClasses1DataContext())
            {
                // 1. On cherche l'employé par son numéro seulement
                var employe = ctx.Employes.FirstOrDefault(u => u.No == noEmploye);

                // 2. On compare le mot de passe saisi au hash enregistré avec bcrypt
                //    (on ne peut pas faire "==" : bcrypt ajoute un sel aléatoire à chaque hachage)
                connexionValide = employe != null && Utilitaires.VerifierMotDePasse(motDePasse, employe.MotDePasse);
                noTrouve = employe != null ? employe.No : 0;
            }

            if (!connexionValide)
            {
                // Même message si le numéro n'existe pas ou si le mot de passe est faux
                MessageBox.Show("Combinaison numéro d'employé et mot de passe incorrecte.",
                    "Connexion", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtBoxMDPasse.Clear();
                txtBoxMDPasse.Focus();
                return;
            }

            // Ouvrir le menu en transmettant le numéro de l'employé
            frM = new frmMenu(noTrouve);

            this.Hide();
            frM.ShowDialog();
            frM.Dispose();
            this.Show();

            // Vider le mot de passe après la déconnexion
            txtBoxMDPasse.Clear();
        }

        private void frmAuthentification_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnConnexion_Click(sender, e);
            }
        }
    }
}