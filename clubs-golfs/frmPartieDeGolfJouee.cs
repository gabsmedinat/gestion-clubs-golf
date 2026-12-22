using clubs_golfs.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clubs_golfs
{
    
    public partial class frmPartieDeGolfJouee : Form
    {
        List<Image> lstImages = new List<Image>();
        DataClasses1DataContext context = new DataClasses1DataContext();
        private int noUtilisateur;            
        public frmPartieDeGolfJouee(int noEmploye)
        {
            InitializeComponent();
            this.noUtilisateur = noEmploye;

            lstImages.AddRange(new Image[]
                {
                    Image.FromFile("Images\\Magog.jpg"),
                    Image.FromFile("Images\\Gaspesie.jpg"),
                    Image.FromFile("Images\\Goldmember.jpg"),
                    Image.FromFile("Images\\Bengala.jpg"),
                    Image.FromFile("Images\\Mousquetaire.jpg"),
                    Image.FromFile("Images\\Nostradamus.jpg")
                }
            );
        }

        private void frmPartieDeGolfJouee_Load(object sender, EventArgs e)
        {
            arrondirBordsDuFormulaire();
            // TODO: 



            // Saisie des valeurs du ComboBox
            cbFiltres.Items.AddRange(new object[] {"Voir toutes les comptes", "Voir seulement les comptes actives"});
            cbFiltres.SelectedItem = cbFiltres.Items[0];

            // Remplissage du DataGrid des abonnements (Left Join abonnements - reabonnements pour avoir tous les abonnements)
            dgvAbonnements.DataSource = obtenirAbonnements().ToList();

            tbRemarque.Visible = false;

            imageTerrain.BackgroundImage = lstImages[0];

            cbTerrains.Items.Clear();
            cbTerrains.Items.AddRange( new object[]
            {
                "Terrain Magog", "Terrain Gaspesie", "Terrain Goldmember", "Terrain Bengala", "Terrain Mousquetaire", "Terrain Nostradamus"
            });
            cbTerrains.SelectedIndex = 0;
            
        }


        private void choisirTerrain(object sender, EventArgs e)
        {
            var terrainSelectionne = cbTerrains.SelectedIndex;
            //MessageBox.Show($"Terrain choisit : {terrainSelectionne}");
            switch(terrainSelectionne)
            {
                case 0:
                    imageTerrain.BackgroundImage = lstImages[0];
                    break;
                case 1:
                    imageTerrain.BackgroundImage = lstImages[1];
                    break;
                case 2:
                    imageTerrain.BackgroundImage = lstImages[2];
                    break;
                case 3:
                    imageTerrain.BackgroundImage = lstImages[3];
                    break;
                case 4:
                    imageTerrain.BackgroundImage = lstImages[4];
                    break;
                case 5:
                    imageTerrain.BackgroundImage = lstImages[5];
                    break;
            }
        }

        private void checkRemarque_CheckedChanged(object sender, EventArgs e)
        {
            if (checkRemarque.Checked)
            {
                tbRemarque.Visible = true;
            }
            else
            {
                tbRemarque.Visible = false;
                tbRemarque.Text = String.Empty;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAjouterPartieJouee_Click(object sender, EventArgs e)
        {
            // Vérifier si l'abonnement est encore valide

            // Insertion d'une partie jouée avec l'idAbonnement, NoTerrain, DatePartie, Pointage et ?Remarque

            var donneesAbonnementChoisit = dgvAbonnements.SelectedRows;         // Ligne de valeurs choisis
            var NoAbonnement = donneesAbonnementChoisit[0].Cells[0].Value.ToString();
            var pointage = tbPointage.Text;
            var terrain = cbTerrains.SelectedIndex + 1;

            if (donneesAbonnementChoisit[0].Cells[4].Value.ToString() == "Non") { MessageBox.Show("Un abonnement actiff est nécessaire pour enregistrer une partie"); return; }
            try
            {
                var nouvellePartie = new PartiesJouees {
                                                    IdAbonnement = NoAbonnement,
                                                    NoTerrain = terrain,
                                                    DatePartie = DateTime.Now,
                                                    Pointage = (pointage != null) ? Convert.ToInt32(pointage) : 0,
                                                    Remarque = (checkRemarque.Checked) ? tbRemarque.Text : null
                                                    };
                context.PartiesJouees.InsertOnSubmit(nouvellePartie);

                MessageBox.Show("Jouée enregistrée avec succès");
                context.SubmitChanges();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Une erreur est survenue : \n\t {ex.Message}");
            }

        }


        // ---------------- Fonctions utilitaires
        /*
            (Gabriel)
            function: arrondirBordsDuFormulaire() est une fonction que j'ai créée avec AI, car il n'y a pas de propriété native permettant un equivalent au "BorderRadius" dont on dispose chez HTML et CSS
        */
        private void arrondirBordsDuFormulaire(int rayon = 5)
        {
            using (var trajectoire = new GraphicsPath())
            {
                int diametre = rayon * 2;

                trajectoire.AddArc(0, 0, diametre, diametre, 180, 90);
                trajectoire.AddArc(Width - diametre, 0, diametre, diametre, 270, 90);
                trajectoire.AddArc(Width - diametre, Height - diametre, diametre, diametre, 0, 90);
                trajectoire.AddArc(0, Height - diametre, diametre, diametre, 90, 90);
                trajectoire.CloseFigure();

                this.Region = new Region(trajectoire);
            }
        }



        private IQueryable<AbonnementAffichage> obtenirAbonnements()
        {
            var requete = (from abonnement in context.Abonnements
                           join reabonnement in context.Reabonnements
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

        private void cbFiltres_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cbFiltres.SelectedIndex == 1)
            {
                dgvAbonnements.DataSource = obtenirAbonnements().Where(abonnement =>
                    abonnement.Active.Equals("Oui"));
            }
            else
            {
                dgvAbonnements.DataSource = obtenirAbonnements().ToList();
            }
        }
    }
}
