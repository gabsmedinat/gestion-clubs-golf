using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Linq;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmStatistiques : Form
    {
        private int noEmploye;
        private List<int> typesEmployesAdmissibles = new List<int> { 1, 2, 3 };
        DataClasses1DataContext dataContext = new DataClasses1DataContext();

        private Color[] couleurs =
                {
                    Color.FromArgb(0x5A, 0x8F, 0x32), // vert
                    Color.FromArgb(0xE3, 0xA7, 0x2F), // ambre
                    Color.FromArgb(0xB5, 0x52, 0x3B), // terracotta
                    Color.FromArgb(0x3E, 0x7C, 0xB1), // bleu
                    Color.FromArgb(0x6B, 0x5B, 0x95), // violet
                    Color.FromArgb(0xC2, 0x56, 0x9B)  // rose
                };


        // Année dont les prix servent de référence quand une année n'a pas de prix défini
        // NB; J'ai ajouté cette constante vu qu'on pourrait eventuellement utiliser d'autres réfèrences pour des années à venir, mais ce n'est qu'un ajout
        private const int ANNEE_PRIX_REFERENCE = 2026;

        // Vrais pendant le remplissage des listes de période (évite les événements en cascade)
        private bool chargementPeriodeAbonnements = false;
        private bool chargementPeriodeDepenses = false;

        public frmStatistiques(int noEmploye)
        {
            InitializeComponent();
            this.noEmploye = noEmploye;
        }

        private void frmStatistiques_Load(object sender, EventArgs e)
        {
            var employe = dataContext.Employes.First(u => u.No == noEmploye);
            var typeEmploye = employe.NoTypeEmploye;

            if (!typesEmployesAdmissibles.Contains(typeEmploye))
            {
                MessageBox.Show("Attention: Votre compte ne dispose pas des permissions nécessaires pour effectuer cette opération.");
                this.Close();
                return;
            }



            // DataGrid des abonnements (la mise à jour de la période configure aussi le graphique)
            editerGrille();
            mettreAJourPeriode();

            //// DataGrid des parties jouées
            alimenterDataGridPartiesJouees(1);
            mettreAJourPeriode();
            configurerGraphiquesPartiesJouees(1);
            
        }


        // Fonction qui gère le changement d'onglet dans ce formulaire, puis choisit les fonctions à exécuter selon ce choix:
        private void tabControlStatistiques_SelectedIndexChanged(object sender, EventArgs e)
        {
            int statistiqueChoisie = tabControlStatistiques.SelectedIndex;
            switch (statistiqueChoisie)
            {
                // Abonnements
                case 0:
                    editerGrille();
                    mettreAJourPeriode();   // Met à jour la liste, la grille, le graphique et les totaux
                    break;

                // Parties jouées
                case 1:
                    alimenterDataGridPartiesJouees(1);
                    editerGrille();
                    mettreAJourPeriode();
                    configurerGraphiquesPartiesJouees(1);
                    break;

                // Dépenses
                case 2:
                    editerGrille();
                    mettreAJourPeriode();   // Met à jour la liste, la grille, le graphique et les totaux
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rbAbonnementsParAnnee_CheckedChanged(object sender, EventArgs e)
        {
            mettreAJourPeriode();
        }


        /*
         * Type Filtre: Valeur du RadioButton de l'onglet Abonnements
         *  Le filtre de période détermine les abonnés affichés. Les prix absents pour une année utilisent ceux de ANNEE_PRIX_REFERENCE.
         * **/
        private void alimenterDataGridAbonnements(int typeFiltre)
        {
            // Filtres de période (null = pas de filtre)
            int? anneeFiltre = null;
            int? moisFiltre = null;

            switch (typeFiltre)
            {
                case 1: // Par année
                    if (cbAbonnementsPeriode.SelectedIndex != 0)     // Pas "--Toutes--"
                    {
                        anneeFiltre = Convert.ToInt32(cbAbonnementsPeriode.SelectedItem);
                    }
                    break;

                case 2: // Mois de l'année courante
                    anneeFiltre = DateTime.Now.Year;
                    if (cbAbonnementsPeriode.SelectedIndex != 0)     // Pas "--Toutes--"
                    {
                        moisFiltre = getMoisIndex(cbAbonnementsPeriode.SelectedItem.ToString());
                    }
                    break;
            }

            // Abonnements de la période
            var abonnementsPeriode = dataContext.Abonnements
                .Where(ab => (anneeFiltre == null || ab.DateAbonnement.Year == anneeFiltre)
                          && (moisFiltre == null || ab.DateAbonnement.Month == moisFiltre));

            dgStatistiquesAbonnements.DataSource =
                (from ab in abonnementsPeriode
                     // Prix de l'année d'inscription (ou de l'année de référence si absent)
                 let prixInscription = (dataContext.PrixDepensesAbonnements
                     .Where(p => p.NoTypeAbonnement == ab.NoTypeAbonnement
                              && p.Annee == ab.DateAbonnement.Year)
                     .Select(p => (decimal?)p.Prix).FirstOrDefault()
                     ?? dataContext.PrixDepensesAbonnements
                     .Where(p => p.NoTypeAbonnement == ab.NoTypeAbonnement
                              && p.Annee == ANNEE_PRIX_REFERENCE)
                     .Select(p => (decimal?)p.Prix).FirstOrDefault()) ?? 0
                 // Dépenses obligatoires de la saison en cours (ou de l'année de référence si absent)
                 let depensesOblig = (dataContext.PrixDepensesAbonnements
                     .Where(p => p.NoTypeAbonnement == ab.NoTypeAbonnement
                              && p.Annee == DateTime.Now.Year)
                     .Select(p => (decimal?)p.DepensesObligatoires).FirstOrDefault()
                     ?? dataContext.PrixDepensesAbonnements
                     .Where(p => p.NoTypeAbonnement == ab.NoTypeAbonnement
                              && p.Annee == ANNEE_PRIX_REFERENCE)
                     .Select(p => (decimal?)p.DepensesObligatoires).FirstOrDefault()) ?? 0
                 // Dépenses faites par cet abonnement pendant la saison en cours
                 let depensesFaites = dataContext.Depenses
                     .Where(d => d.IdAbonnement == ab.Id
                              && d.DateDepense.Year == DateTime.Now.Year)
                     .Select(d => (decimal?)d.Montant)
                     .Sum() ?? 0
                 // Renouvellements de cet abonnement
                 let renouvellements = dataContext.Reabonnements
                     .Where(r => r.IdAbonnement == ab.Id)
                 select new
                 {
                     NoAbonnement = ab.Id,
                     Abonné = $"{ab.Prenom} {ab.Nom}",
                     DateInscription = ab.DateAbonnement,
                     Type = ab.NoTypeAbonnement,
                     Prix = prixInscription,
                     DepensesOblig = depensesOblig,
                     DepensesFaites = depensesFaites,
                     NbRenouvellements = renouvellements.Count(),
                     DerniereAnneeRenouvelee = renouvellements
                         .Select(r => (int?)r.DateRenouvellement.Year)
                         .Max(),
                     // Prix d'inscription + prix du type pour l'année de chaque renouvellement
                     TotalFacture = prixInscription + (renouvellements
                         .Select(r => (dataContext.PrixDepensesAbonnements
                             .Where(p => p.NoTypeAbonnement == ab.NoTypeAbonnement
                                      && p.Annee == r.DateRenouvellement.Year)
                             .Select(p => (decimal?)p.Prix).FirstOrDefault()
                             ?? dataContext.PrixDepensesAbonnements
                             .Where(p => p.NoTypeAbonnement == ab.NoTypeAbonnement
                                      && p.Annee == ANNEE_PRIX_REFERENCE)
                             .Select(p => (decimal?)p.Prix).FirstOrDefault()))
                         .Sum() ?? 0)
                 })
                // Calculs finaux et mise en forme des montants à 2 décimales
                .AsEnumerable()
                .Select(x =>
                {
                    // Dernière année payée : inscription ou renouvellement, la plus récente
                    int anneePayee = Math.Max(x.DateInscription.Year, x.DerniereAnneeRenouvelee ?? 0);
                    // Ce qui reste à dépenser pour la saison en cours
                    decimal reste = Math.Max(0m, x.DepensesOblig - x.DepensesFaites);

                    return new
                    {
                        x.NoAbonnement,
                        x.Abonné,
                        x.DateInscription,
                        x.Type,
                        Prix = x.Prix.ToString("N2"),
                        DepensesOblig = x.DepensesOblig.ToString("N2"),
                        DepensesFaites = x.DepensesFaites.ToString("N2"),
                        Reste = reste.ToString("N2"),
                        x.NbRenouvellements,
                        AnneePayee = anneePayee,
                        Statut = anneePayee >= DateTime.Now.Year ? "Actif" : "Non renouvelé",
                        TotalFacture = x.TotalFacture.ToString("N2")
                    };
                })
                .ToList();
        }



        /*
         * Type Filtre: Valeur du RadioButton de l'onglet Parties Jouées
         * **/
        private void alimenterDataGridPartiesJouees(int typeFiltre)
        {
            // Obtenir données des filtres:
            var periodeChoisie = cbPartiesJoueesPeriode.SelectedIndex;
            switch (typeFiltre)
            {
                case 1:  // Par Année

                    if (periodeChoisie == 0)     // Si le choix de la période est "Tous"
                    {
                        dgStatistiquesPartiesJouees.DataSource =
                            from pJouee in dataContext.PartiesJouees
                            join terrain in dataContext.Terrains on pJouee.NoTerrain equals terrain.No
                            join abonne in dataContext.Abonnements on pJouee.IdAbonnement equals abonne.Id
                            select new
                            {
                                Terrain = terrain.Nom,
                                Abonne = $"{abonne.Prenom} {abonne.Nom}",
                                Date = pJouee.DatePartie,
                                PointageAcummulé = pJouee.Pointage
                            };
                    }
                    else
                    {
                        int choixAnnee = Convert.ToInt32(cbPartiesJoueesPeriode.SelectedItem);

                        dgStatistiquesPartiesJouees.DataSource =
                            from pJouee in dataContext.PartiesJouees
                            join terrain in dataContext.Terrains on pJouee.NoTerrain equals terrain.No
                            join abonne in dataContext.Abonnements on pJouee.IdAbonnement equals abonne.Id
                            where pJouee.DatePartie.Year == choixAnnee
                            select new
                            {
                                Terrain = terrain.Nom,
                                Abonne = $"{abonne.Prenom} {abonne.Nom}",
                                Date = pJouee.DatePartie,
                                PointageAccumulé = pJouee.Pointage
                            };
                    }
                    break;

                case 2:     // Par mois de l'année courante
                    if (periodeChoisie == 0)                // Si le choix de la période est "Tous"
                    {
                        dgStatistiquesPartiesJouees.DataSource =
                            from pJouee in dataContext.PartiesJouees
                            join terrain in dataContext.Terrains on pJouee.NoTerrain equals terrain.No
                            join abonne in dataContext.Abonnements on pJouee.IdAbonnement equals abonne.Id
                            where pJouee.DatePartie.Year == DateTime.Now.Year
                            select new
                            {
                                Terrain = terrain.Nom,
                                Abonne = $"{abonne.Prenom} {abonne.Nom}",
                                Date = pJouee.DatePartie,
                                PointageAccumulé = pJouee.Pointage
                            };
                    }
                    else
                    {
                        int choixMois = getMoisIndex(cbPartiesJoueesPeriode.SelectedItem.ToString());

                        dgStatistiquesPartiesJouees.DataSource =
                            from pJouee in dataContext.PartiesJouees
                            join terrain in dataContext.Terrains on pJouee.NoTerrain equals terrain.No
                            join abonne in dataContext.Abonnements on pJouee.IdAbonnement equals abonne.Id
                            where pJouee.DatePartie.Year == DateTime.Now.Year && pJouee.DatePartie.Month == choixMois
                            select new
                            {
                                Terrain = terrain.Nom,
                                Abonne = $"{abonne.Prenom} {abonne.Nom}",
                                Date = pJouee.DatePartie,
                                PointageAccumulé = pJouee.Pointage
                            };
                    }
                    break;
            }
        }



        /*
         * Type Filtre: Valeur du RadioButton de l'onglet Dépenses
         * **/
        private void alimenterDataGridDepenses(int typeFiltre)
        {
            int? anneeFiltre = null;
            int? moisFiltre = null;

            switch (typeFiltre)
            {
                case 1:
                    if (cbDepensesPeriode.SelectedIndex != 0)
                    {
                        anneeFiltre = Convert.ToInt32(cbDepensesPeriode.SelectedItem);
                    }
                    break;

                case 2:
                    anneeFiltre = DateTime.Now.Year;
                    if (cbDepensesPeriode.SelectedIndex != 0)
                    {
                        moisFiltre = getMoisIndex(cbDepensesPeriode.SelectedItem.ToString());
                    }
                    break;
            }

            var depensesPeriode = dataContext.Depenses
                .Where(d => (anneeFiltre == null || d.DateDepense.Year == anneeFiltre) && (moisFiltre == null || d.DateDepense.Month == moisFiltre));

            var depensesParType = (from d in depensesPeriode
                                   join ab in dataContext.Abonnements on d.IdAbonnement equals ab.Id
                                   group d by ab.NoTypeAbonnement into g
                                   select new { Type = g.Key, Total = g.Sum(x => x.Montant) })
                                  .ToList();

            var lignes = (from type in dataContext.TypesAbonnement.ToList()
                          let nbAbonnes = dataContext.Abonnements.Count(a => a.NoTypeAbonnement == type.No)
                          let total = depensesParType
                                .Where(t => t.Type == type.No)
                                .Select(t => t.Total)
                                .DefaultIfEmpty(0m)
                                .Sum()
                          orderby total descending
                          select new
                          {
                              TypeAbonnement = type.Description,
                              Abonnés = nbAbonnes,
                              Dépenses = total,
                              MoyenneParAbonné = nbAbonnes == 0 ? 0m : total / nbAbonnes
                          }).ToList();

            int nbTotal = lignes.Sum(x => x.Abonnés);
            decimal totalGeneral = lignes.Sum(x => x.Dépenses);

            var affichage = lignes.Select(x => new
            {
                x.TypeAbonnement,
                x.Abonnés,
                Dépenses = x.Dépenses.ToString("N2") + " $",
                MoyenneParAbonné = x.MoyenneParAbonné.ToString("N2") + " $"
            });

            var ligneTotal = new[]
            {
                new
                {
                    TypeAbonnement = "TOTAL",
                    Abonnés = nbTotal,
                    Dépenses = totalGeneral.ToString("N2") + " $",
                    MoyenneParAbonné = (nbTotal == 0 ? 0m : totalGeneral / nbTotal).ToString("N2") + " $"
                }
            };

            dgStatistiquesDepenses.DataSource = affichage.Concat(ligneTotal).ToList();
        }

        /* Synthèse Abonnements:
         Calcule les totaux affichés sous les statistiques d'abonnements, selon la période choisie:
            - Toutes les périodes (Par année, "--Toutes--"): nombre total d'abonnés et revenu cumulé
            - Année choisie: abonnés inscrits cette année et revenu cobré pendant cette année
            - Mois de l'année courante: abonnés inscrits ce mois (ou toute l'année si "--Toutes--") et revenu cobré pendant cette période
            Revenu = prix des inscriptions de la période + prix des renouvellements faits pendant la période
         */
        private void calculerAbonnementsTotauxDeLaPeriode(int typeFiltre)
        {
            // Filtres de période (null = pas de filtre)
            int? anneeFiltre = null;
            int? moisFiltre = null;

            switch (typeFiltre)
            {
                case 1: // Par année
                    if (cbAbonnementsPeriode.SelectedIndex != 0)     // Pas "--Toutes--"
                    {
                        anneeFiltre = Convert.ToInt32(cbAbonnementsPeriode.SelectedItem);
                    }
                    break;

                case 2: // Mois de l'année courante
                    anneeFiltre = DateTime.Now.Year;
                    if (cbAbonnementsPeriode.SelectedIndex != 0)     // Pas "--Toutes--"
                    {
                        moisFiltre = getMoisIndex(cbAbonnementsPeriode.SelectedItem.ToString());
                    }
                    break;
            }

            // Abonnements inscrits pendant la période
            var abonnementsPeriode = dataContext.Abonnements
                .Where(ab => (anneeFiltre == null || ab.DateAbonnement.Year == anneeFiltre)
                          && (moisFiltre == null || ab.DateAbonnement.Month == moisFiltre));

            // Renouvellements faits pendant la période
            var renouvellementsPeriode = dataContext.Reabonnements
                .Where(r => (anneeFiltre == null || r.DateRenouvellement.Year == anneeFiltre)
                          && (moisFiltre == null || r.DateRenouvellement.Month == moisFiltre));

            int reqNbAbonnes = abonnementsPeriode.Count();

            // Type d'abonnement le plus fréquent de la période
            var typeLePlusFrequent = abonnementsPeriode
                .GroupBy(ab => ab.NoTypeAbonnement)
                .Select(g => new { Type = g.Key, Nombre = g.Count() })
                .OrderByDescending(g => g.Nombre)
                .FirstOrDefault();

            if (typeLePlusFrequent == null)
            {
                txtAbonnementPrefere.Text = "Aucun";
            }
            else
            {
                // Description du type, pour afficher son nom plutôt que son numéro
                string descriptionType = dataContext.TypesAbonnement
                    .Where(t => t.No == typeLePlusFrequent.Type)
                    .Select(t => t.Description)
                    .FirstOrDefault();

                txtAbonnementPrefere.Text = $"{descriptionType} ({typeLePlusFrequent.Nombre})";
            }

            // Revenu des inscriptions : prix du type pour l'année d'inscription (ou de référence si absent)
            decimal revenuInscriptions = abonnementsPeriode
                .Select(ab => (decimal?)((dataContext.PrixDepensesAbonnements
                .Where(p => p.NoTypeAbonnement == ab.NoTypeAbonnement && p.Annee == ab.DateAbonnement.Year)
                .Select(p => (decimal?)p.Prix).FirstOrDefault() ?? dataContext.PrixDepensesAbonnements
                .Where(p => p.NoTypeAbonnement == ab.NoTypeAbonnement && p.Annee == ANNEE_PRIX_REFERENCE)
                .Select(p => (decimal?)p.Prix).FirstOrDefault()) ?? 0)).Sum() ?? 0;

            // Revenu des renouvellements : prix du type pour l'année de chaque renouvellement (ou de référence si absent)
            decimal revenuRenouvellements = (from r in renouvellementsPeriode
                                             join ab in dataContext.Abonnements
                                             on r.IdAbonnement equals ab.Id
                                             select (decimal?)((dataContext.PrixDepensesAbonnements
                                                 .Where(p => p.NoTypeAbonnement == ab.NoTypeAbonnement && p.Annee == r.DateRenouvellement.Year)
                                                 .Select(p => (decimal?)p.Prix).FirstOrDefault() ?? dataContext.PrixDepensesAbonnements
                                                 .Where(p => p.NoTypeAbonnement == ab.NoTypeAbonnement && p.Annee == ANNEE_PRIX_REFERENCE)
                                                 .Select(p => (decimal?)p.Prix).FirstOrDefault()) ?? 0)).Sum() ?? 0;

            decimal reqRevenuTotal = revenuInscriptions + revenuRenouvellements;

            txtNbAbonnes.Text = reqNbAbonnes.ToString();
            txtRevenuAnnuel.Text = reqRevenuTotal.ToString("N2") + " $";
        }

        /*
         Synthèse de l'onglet Dépenses, selon la période choisie:
            - Total des dépenses de la période
            - Moyenne par mois (total / nombre de mois distincts où il y a eu des dépenses)
            - Type d'abonnement qui dépense le plus pendant la période
         */
        private void calculerDepensesTotaux(int typeFiltre)
        {
            int? anneeFiltre = null;
            int? moisFiltre = null;

            switch (typeFiltre)
            {
                case 1: // Par année
                    if (cbDepensesPeriode.SelectedIndex != 0)     // Pas "--Toutes--"
                    {
                        anneeFiltre = Convert.ToInt32(cbDepensesPeriode.SelectedItem);
                    }
                    break;

                case 2: // Mois de l'année courante
                    anneeFiltre = DateTime.Now.Year;
                    if (cbDepensesPeriode.SelectedIndex != 0)     // Pas "--Toutes--"
                    {
                        moisFiltre = getMoisIndex(cbDepensesPeriode.SelectedItem.ToString());
                    }
                    break;
            }

            // Dépenses de la période
            var depensesPeriode = dataContext.Depenses
                .Where(d => (anneeFiltre == null || d.DateDepense.Year == anneeFiltre) && (moisFiltre == null || d.DateDepense.Month == moisFiltre));

            decimal totalDepenses = depensesPeriode
                .Select(d => (decimal?)d.Montant)
                .Sum() ?? 0;

            // Nombre de mois distincts (année + mois) où il y a eu des dépenses
            int nbMois = depensesPeriode
                .Select(d => new { d.DateDepense.Year, d.DateDepense.Month })
                .Distinct()
                .Count();

            decimal moyenneMois = nbMois == 0 ? 0 : totalDepenses / nbMois;

            // Type d'abonnement qui dépense le plus pendant la période
            var typeLePlusDepensier = (from d in depensesPeriode
                                       join ab in dataContext.Abonnements
                                       on d.IdAbonnement equals ab.Id
                                       group d by ab.NoTypeAbonnement into g
                                       select new { Type = g.Key, Total = g.Sum(x => x.Montant) })
                                      .OrderByDescending(g => g.Total)
                                      .FirstOrDefault();

            txtTotalDepenses.Text = totalDepenses.ToString("N2") + " $";
            txtMoyenneDepensesParMois.Text = moyenneMois.ToString("N2") + " $";

            if (typeLePlusDepensier == null)
            {
                txtAbonnementDepensier.Text = "Aucun";
            }
            else
            {
                string descriptionType = dataContext.TypesAbonnement
                    .Where(t => t.No == typeLePlusDepensier.Type)
                    .Select(t => t.Description)
                    .FirstOrDefault();

                txtAbonnementDepensier.Text = $"{descriptionType} ({typeLePlusDepensier.Total.ToString("N2")} $)";
            }
        }

        /*
         Synthèse de l'onglet Parties jouées, selon la période choisie:
            - Nombre total de parties jouées de la période
            - Moyenne par mois (total / nombre de mois distincts où il y a eu des parties)
            - Terrain le plus fréquenté de la période
         */
        private void calculerTotauxPartiesJoueesDeLaPeriode(int typeFiltre)
        {
            int? anneeFiltre = null;
            int? moisFiltre = null;

            switch (typeFiltre)
            {
                case 1:
                    if (cbPartiesJoueesPeriode.SelectedIndex != 0)
                    {
                        anneeFiltre = Convert.ToInt32(cbPartiesJoueesPeriode.SelectedItem);
                    }
                    break;

                case 2:
                    anneeFiltre = DateTime.Now.Year;
                    if (cbPartiesJoueesPeriode.SelectedIndex != 0)
                    {
                        moisFiltre = getMoisIndex(cbPartiesJoueesPeriode.SelectedItem.ToString());
                    }
                    break;
            }

            var partiesPeriode = dataContext.PartiesJouees
                .Where(pj => (anneeFiltre == null || pj.DatePartie.Year == anneeFiltre)
                          && (moisFiltre == null || pj.DatePartie.Month == moisFiltre));

            int totalParties = partiesPeriode.Count();

            double pointageMoyen = partiesPeriode
                .Select(pj => (double?)pj.Pointage)
                .Average() ?? 0;

            var terrainPlusFrequent = (from pj in partiesPeriode
                                       join terrain in dataContext.Terrains on pj.NoTerrain equals terrain.No
                                       group pj by terrain.Nom into g
                                       select new { Nom = g.Key, Nombre = g.Count() })
                                      .OrderByDescending(g => g.Nombre)
                                      .FirstOrDefault();

            txtTotalPartiesJouees.Text = totalParties.ToString();
            txtMoyennePartiesJoueesParMois.Text = pointageMoyen.ToString("N2");

            if (terrainPlusFrequent == null)
            {
                txtTerrainPlusFrequente.Text = "Aucun";
            }
            else
            {
                txtTerrainPlusFrequente.Text = $"{terrainPlusFrequent.Nom} ({terrainPlusFrequent.Nombre})";
            }
        }


        /* NB (Gabriel): Cette fonction (Creer des colonnes dans un graphique + Changer les couleurs) s'inspire d'un exemple donné par
                Claude après de lui demander comment ajouter 5 'séries' différentes dans un même point des abcisses de ma graphique.
        */
        private void editerGrille()
        {

            int ongletChoisi = tabControlStatistiques.SelectedIndex;

            //ONGLET ABONNEMENTS
            // Choix du nom Type1 ... TypeN (Je l'ai choisi ainsi, car le numéro (n) peut être facilement manipulé avec un itérateur)
            graphAbonnements.Series.Clear();
            graphAbonnements.Series.Add("Type1");
            graphAbonnements.Series.Add("Type2");
            graphAbonnements.Series.Add("Type3");
            graphAbonnements.Series.Add("Type4");
            graphAbonnements.Series.Add("Type5");
            graphAbonnements.Series.Add("Type6");

            // Assigner des couleurs selon la variable privée de classe "couleurs"
            for (int i = 0; i < graphAbonnements.Series.Count; i++)
            {
                graphAbonnements.Series[i].Color = couleurs[i % couleurs.Length];
            }

            var abonnementsAxeX = graphAbonnements.ChartAreas[0].AxisX;

            abonnementsAxeX.Interval = 1;                    // Garantir que toutes les étiquetes des abcisses soient visibles
            abonnementsAxeX.IsLabelAutoFit = false;          // Eviter tout comportement automatique qui pourrait abimer la mise en forme
            abonnementsAxeX.LabelStyle.Angle = -45;          // Rotation des textes de 45°
            abonnementsAxeX.LabelStyle.Font = new Font("Segoe UI", 8F, FontStyle.Regular); // Reduction de la police des textes


            //ONGLET PARTIES JOUÉES
            graphPartiesJouees.Series.Clear();
            graphPartiesJouees.Series.Add("Type1");
            graphPartiesJouees.Series.Add("Type2");
            graphPartiesJouees.Series.Add("Type3");
            graphPartiesJouees.Series.Add("Type4");
            graphPartiesJouees.Series.Add("Type5");
            graphPartiesJouees.Series.Add("Type6");

            for (int i = 0; i < graphPartiesJouees.Series.Count; i++)
            {
                graphPartiesJouees.Series[i].Color = couleurs[i % couleurs.Length];
            }

            var partiesJoueesAxeX = graphPartiesJouees.ChartAreas[0].AxisX;

            partiesJoueesAxeX.Interval = 1;                    // Garantir que toutes les étiquetes des abcisses soient visibles
            partiesJoueesAxeX.IsLabelAutoFit = false;          // Eviter tout comportement automatique qui pourrait abimer la mise en forme
            partiesJoueesAxeX.LabelStyle.Angle = -45;          // Rotation des textes de 45°
            partiesJoueesAxeX.LabelStyle.Font = new Font("Segoe UI", 8F, FontStyle.Regular); // Reduction de la police des textes

            // ONGLET DÉPENSES
            graphDepenses.Series.Clear();
            graphDepenses.Series.Add("Type1");
            graphDepenses.Series.Add("Type2");
            graphDepenses.Series.Add("Type3");
            graphDepenses.Series.Add("Type4");
            graphDepenses.Series.Add("Type5");
            graphDepenses.Series.Add("Type6");

            // Assigner des couleurs selon la variable privée de classe "couleurs"
            for (int i = 0; i < graphDepenses.Series.Count; i++)
            {
                graphDepenses.Series[i].Color = couleurs[i % couleurs.Length];
            }

            var depensesAxeX = graphDepenses.ChartAreas[0].AxisX;

            depensesAxeX.Interval = 1;                    // Garantir que toutes les étiquetes des abcisses soient visibles
            depensesAxeX.IsLabelAutoFit = false;          // Eviter tout comportement automatique qui pourrait abimer la mise en forme
            depensesAxeX.LabelStyle.Angle = -45;          // Rotation des textes de 45°
            depensesAxeX.LabelStyle.Font = new Font("Segoe UI", 8F, FontStyle.Regular); // Reduction de la police des textes
        }


        /*
         Fonction qui gère la graphique (Chart) et trace les lignes selon les données choisies au moment de son exécution.
            Valeurs d'entrée (pas forcément comme argument):
                - Année d'intérêt
                - Période (Année ou Mois)

            Référence d'où j'ai trouvé des informations pertinentes pour cette partie:
            https://www.google.com/search?q=Using+chart+Column+in+.NET+forms&rlz=1C1UEAD_enCA1138CA1138&oq=usin&gs_lcrp=EgZjaHJvbWUqCAgAEEUYJxg7MggIABBFGCcYOzIGCAEQRRg5MgcIAhAAGIAEMg0IAxAAGJIDGIAEGLgEMg0IBBAAGJIDGIAEGIoFMgYIBRBFGEEyBggGEEUYQTIGCAcQRRhB0gEIMTAwNWowajeoAgCwAgA&sourceid=chrome&source=chrome.ob&ie=UTF-8#sv=CAUSGQoIOGY5N2U4N2ISCzczS1pBWUp4Uk00GAAgh-qYkQVSAggB
         */
        private void configurerGraphiquesAbonnements(int typeGraphique)
        {
            // Pour chaque catégorie précédemment créée, generer des points en fonction du nombre d'abonnements par type d'abonnement
            switch (typeGraphique)
            {
                case 1: // Abonnements par Année
                    for (int i = 1; i <= graphAbonnements.Series.Count; i++)
                    {
                        var abonnementsParAnnee = (from abonnement in dataContext.Abonnements
                                                   where abonnement.NoTypeAbonnement == i           // Filtre par type d'abonnement
                                                   group abonnement by abonnement.DateAbonnement.Year into grpAnnee
                                                   select new
                                                   {
                                                       Annee = grpAnnee.Key,
                                                       NombreAbonnements = grpAnnee.Count()
                                                   }).ToList();

                        foreach (var annee in abonnementsParAnnee)
                        {
                            graphAbonnements.Series[$"Type{i}"].Points.AddXY(annee.Annee, annee.NombreAbonnements);
                            graphAbonnements.Series[$"Type{i}"]["PointWidth"] = "0.8";
                        }
                    }
                    break;

                // Cas abonnements par mois de l'année courante
                case 2:
                    for (int i = 1; i <= graphAbonnements.Series.Count; i++)
                    {
                        var abonnementsParMois = (from abonnement in dataContext.Abonnements
                                                  where abonnement.DateAbonnement.Year == DateTime.Now.Year // Filtre pour l'année courante
                                                  && abonnement.NoTypeAbonnement == i                       // Filtre aussi par type d'abonnement
                                                  group abonnement by abonnement.DateAbonnement.Month into grpMois
                                                  select new
                                                  {
                                                      Mois = getMois(grpMois.Key),
                                                      NombreAbonnements = grpMois.Count()
                                                  }).ToList();

                        foreach (var mois in abonnementsParMois)
                        {
                            graphAbonnements.Series[$"Type{i}"].Points.AddXY(mois.Mois, mois.NombreAbonnements);
                            graphAbonnements.Series[$"Type{i}"]["PointWidth"] = "0.8";
                        }

                    }
                    break;
            }
        }


        private void configurerGraphiquesPartiesJouees(int typeGraphique)
        {
            // Pour chaque catégorie précédemment créée, generer des points en fonction du nombre de parties jouées par terrain
            switch (typeGraphique)
            {
                case 1: // Parties jouées par Année
                    for (int i = 1; i <= graphPartiesJouees.Series.Count; i++)
                    {
                        var partiesJoueesParAnnee = (from pj in dataContext.PartiesJouees
                                                     where pj.NoTerrain == i           // Filtre par terrain
                                                     group pj by pj.DatePartie.Year into grpAnnee
                                                     select new
                                                     {
                                                         Annee = grpAnnee.Key,
                                                         PartiesJouees = grpAnnee.Count()
                                                     }).ToList();

                        foreach (var annee in partiesJoueesParAnnee)
                        {
                            graphPartiesJouees.Series[$"Type{i}"].Points.AddXY(annee.Annee, annee.PartiesJouees);
                            graphPartiesJouees.Series[$"Type{i}"]["PointWidth"] = "0.8";
                        }
                    }
                    break;

                // Cas parties jouées par mois de l'année courante
                case 2:
                    for (int i = 1; i <= graphPartiesJouees.Series.Count; i++)
                    {
                        var abonnementsParMois = (from pj in dataContext.PartiesJouees
                                                  where pj.DatePartie.Year == DateTime.Now.Year // Filtre pour l'année courante
                                                  && pj.NoTerrain == i                       // Filtre aussi par terrain
                                                  group pj by pj.DatePartie.Month into grpMois
                                                  select new
                                                  {
                                                      Mois = getMois(grpMois.Key),
                                                      PartiesJouees = grpMois.Count()
                                                  }).ToList();

                        foreach (var mois in abonnementsParMois)
                        {
                            graphPartiesJouees.Series[$"Type{i}"].Points.AddXY(mois.Mois, mois.PartiesJouees);
                            graphPartiesJouees.Series[$"Type{i}"]["PointWidth"] = "0.8";
                        }
                    }
                    break;
            }
        }


        /*
         * Type Filtre: Graphique de l'onglet Dépenses
         *  Dépenses par type d'abonnement, cumulées par année (1) ou par mois de l'année courante (2)
         * **/
        private void configurerGraphiqueDepenses(int typeGraphique)
        {
            switch (typeGraphique)
            {
                case 1: // Dépenses par Année
                    for (int i = 1; i <= graphDepenses.Series.Count; i++)
                    {
                        var depensesParAnnee = (from depense in dataContext.Depenses
                                                join abonnement in dataContext.Abonnements
                                                on depense.IdAbonnement equals abonnement.Id
                                                where abonnement.NoTypeAbonnement == i          // Filtre par type d'abonnement
                                                group depense by depense.DateDepense.Year into grpAnnee
                                                select new
                                                {
                                                    Annee = grpAnnee.Key,
                                                    TotalDepenses = grpAnnee.Sum(d => d.Montant)
                                                }).ToList();

                        foreach (var annee in depensesParAnnee)
                        {
                            graphDepenses.Series[$"Type{i}"].Points.AddXY(annee.Annee, (double)annee.TotalDepenses);
                            graphDepenses.Series[$"Type{i}"]["PointWidth"] = "0.8";
                        }
                    }
                    break;

                // Cas dépenses par mois de l'année courante
                case 2:
                    for (int i = 1; i <= graphDepenses.Series.Count; i++)
                    {
                        var depensesParMois = (from depense in dataContext.Depenses
                                               join abonnement in dataContext.Abonnements
                                               on depense.IdAbonnement equals abonnement.Id
                                               where depense.DateDepense.Year == DateTime.Now.Year   // Filtre pour l'année courante
                                               && abonnement.NoTypeAbonnement == i                   // Filtre aussi par type d'abonnement
                                               group depense by depense.DateDepense.Month into grpMois
                                               select new
                                               {
                                                   Mois = getMois(grpMois.Key),
                                                   TotalDepenses = grpMois.Sum(d => d.Montant)
                                               }).ToList();

                        foreach (var mois in depensesParMois)
                        {
                            graphDepenses.Series[$"Type{i}"].Points.AddXY(mois.Mois, (double)mois.TotalDepenses);
                            graphDepenses.Series[$"Type{i}"]["PointWidth"] = "0.8";
                        }
                    }
                    break;
            }
        }

        private void reinitialiserPoints()
        {
            // ONGLET ABONNEMENTS
            for (int i = 0; i < graphAbonnements.Series.Count; i++)
            {
                graphAbonnements.Series[i].Points.Clear();
            }
            // ONGLET PARTIES JOUÉES
            for (int i = 0; i < graphPartiesJouees.Series.Count; i++)
            {
                graphPartiesJouees.Series[i].Points.Clear();
            }
            // ONGLET DÉPENSES
            for (int i = 0; i < graphDepenses.Series.Count; i++)
            {
                graphDepenses.Series[i].Points.Clear();
            }
        }



        /*
         * Fonction d'usage fréquent
         *  Identifie les années et le mois selon l'année choisie afin d'alimenter la liste déroulante avec des données significatives
         *  Aussi, il ordonne les valeurs par année en ordre croissant (si choix: Année) ou par mois de l'année (Si choix: Mois de l'année)
         *  Valeurs par défaut: statistiques pour l'année COURANTE (Executée ainsi dans le OnLoad)
         *  Finalement, calcul des totaux et données intéressantes liées à la période choisie
         *  IMPORTANT: Cette fonction effectue les mêmes actions peu importe l'onglet choisit
         */
        private void mettreAJourPeriode()
        {
            switch (tabControlStatistiques.SelectedIndex)
            {
                // CAS ONGLET ABONNEMENT
                case 0:
                    chargementPeriodeAbonnements = true;   // Pas d'événements pendant le remplissage de la liste
                    try
                    {
                        if (rbAbonnementsParAnnee.Checked)
                        {
                            var valeursPeriode = dataContext.Abonnements
                                .OrderBy(abon => Convert.ToDateTime(abon.DateAbonnement).Year)      // Ordonne par année
                                .Select(abon => Convert.ToDateTime(abon.DateAbonnement).Year);

                            // Remplissage des items dans le Combo Box (Liste déroulante)
                            cbAbonnementsPeriode.Items.Clear();
                            cbAbonnementsPeriode.Items.Add("--Toutes--");
                            foreach (var item in valeursPeriode)
                            {
                                if (!cbAbonnementsPeriode.Items.Contains(item))
                                {
                                    cbAbonnementsPeriode.Items.Add(item);
                                }
                            }
                            cbAbonnementsPeriode.SelectedIndex = cbAbonnementsPeriode.Items.Count - 1;
                        }
                        else
                        {
                            // Acquérir mois où il y a eu des abonnements pendant l'année courante
                            var valeursPeriode = dataContext.Abonnements
                                .Where(abon => Convert.ToDateTime(abon.DateAbonnement).Year == DateTime.Now.Year)
                                .OrderBy(abon => Convert.ToDateTime(abon.DateAbonnement).Month) // Ordonne en ordre de mois de l'année
                                .Select(abon => abon.DateAbonnement.Month)
                                .Distinct();

                            cbAbonnementsPeriode.Items.Clear();
                            cbAbonnementsPeriode.Items.Add("--Toutes--");
                            foreach (var item in valeursPeriode)
                            {
                                if (!cbAbonnementsPeriode.Items.Contains(getMois(item)))
                                {
                                    cbAbonnementsPeriode.Items.Add(getMois(item));
                                }
                            }
                            cbAbonnementsPeriode.SelectedIndex = 0;
                        }
                    }
                    finally
                    {
                        chargementPeriodeAbonnements = false;
                    }

                    // Mise à jour unique de la grille, du graphique et des totaux
                    int typeAbonnements = rbAbonnementsMoisAnneeCourante.Checked ? 2 : 1;
                    reinitialiserPoints();
                    configurerGraphiquesAbonnements(typeAbonnements);
                    alimenterDataGridAbonnements(typeAbonnements);
                    calculerAbonnementsTotauxDeLaPeriode(typeAbonnements);
                    break;


                // CAS ONGLET PARTIES JOUÉES
                case 1:
                    // Si radio button par Anée est choisi
                    if (rbPartiesJoueesAnnee.Checked)
                    {
                        var valeursPeriode = dataContext.PartiesJouees
                            .OrderBy(pj => Convert.ToDateTime(pj.DatePartie).Year)
                            .Select(pj => Convert.ToDateTime(pj.DatePartie).Year);

                        // Remplissage des items dans liste déroulante
                        cbPartiesJoueesPeriode.Items.Clear();
                        cbPartiesJoueesPeriode.Items.Add("--Toutes--");
                        foreach (var item in valeursPeriode)
                        {
                            if (!cbPartiesJoueesPeriode.Items.Contains(item))
                            {
                                cbPartiesJoueesPeriode.Items.Add(item);
                            }
                        }
                        cbPartiesJoueesPeriode.SelectedIndex = cbPartiesJoueesPeriode.Items.Count - 1;
                        reinitialiserPoints();
                        configurerGraphiquesPartiesJouees(1);
                        alimenterDataGridPartiesJouees(1);
                    }

                    // Si radio button mois de l'année courante est choisi:
                    if (rbPartiesJoueesMoisAnneeCourante.Checked)
                    {

                        var valeursPeriode = dataContext.PartiesJouees
                            .Where(pj => Convert.ToDateTime(pj.DatePartie).Year == DateTime.Now.Year)
                            .OrderBy(pj => Convert.ToDateTime(pj.DatePartie).Month) // Ordonne en ordre de mois de l'année
                            .Select(pj => pj.DatePartie.Month)
                            .Distinct();

                        cbPartiesJoueesPeriode.Items.Clear();
                        cbPartiesJoueesPeriode.Items.Add("--Toutes--");
                        foreach (var item in valeursPeriode)
                        {
                            if (!cbPartiesJoueesPeriode.Items.Contains(item))
                            {
                                cbPartiesJoueesPeriode.Items.Add(getMois(item));
                            }
                        }
                        cbPartiesJoueesPeriode.SelectedIndex = 0;
                        reinitialiserPoints();
                        configurerGraphiquesPartiesJouees(2);
                        alimenterDataGridPartiesJouees(2);
                    }

                    calculerTotauxPartiesJoueesDeLaPeriode(rbPartiesJoueesMoisAnneeCourante.Checked ? 2 : 1);
                    break;

                // CAS ONGLET DÉPENSES
                case 2:
                    rafraichirDepenses();
                    break;

            }

        }

        private void chargerPeriodeDepenses()
        {
            chargementPeriodeDepenses = true;
            try
            {
                cbDepensesPeriode.Items.Clear();
                cbDepensesPeriode.Items.Add("--Toutes--");

                if (rbDepensesParAnnee.Checked)
                {
                    var annees = dataContext.Depenses
                        .Select(d => d.DateDepense.Year)
                        .Distinct()
                        .OrderBy(a => a)
                        .ToList();

                    foreach (var annee in annees)
                    {
                        cbDepensesPeriode.Items.Add(annee);
                    }
                    cbDepensesPeriode.SelectedIndex = cbDepensesPeriode.Items.Count - 1;
                }
                else
                {
                    var mois = dataContext.Depenses
                        .Where(d => d.DateDepense.Year == DateTime.Now.Year)
                        .Select(d => d.DateDepense.Month)
                        .Distinct()
                        .OrderBy(m => m)
                        .ToList();

                    foreach (var m in mois)
                    {
                        cbDepensesPeriode.Items.Add(getMois(m));
                    }
                    cbDepensesPeriode.SelectedIndex = 0;
                }
            }
            finally
            {
                chargementPeriodeDepenses = false;
            }
        }

        private void rafraichirDepenses()
        {
            chargerPeriodeDepenses();

            int typeDepenses = rbDepensesMoisAnneeCourante.Checked ? 2 : 1;
            reinitialiserPoints();
            configurerGraphiqueDepenses(typeDepenses);
            alimenterDataGridDepenses(typeDepenses);
            calculerDepensesTotaux(typeDepenses);
        }

        private string getMois(int mois)
        {
            if (mois < 1 || mois > 12) return "";
            string texteMois = "";
            switch (mois)
            {
                case 1:
                    texteMois = "Janvier";
                    break;
                case 2:
                    texteMois = "Février";
                    break;
                case 3:
                    texteMois = "Mars";
                    break;
                case 4:
                    texteMois = "Avril";
                    break;
                case 5:
                    texteMois = "Mai";
                    break;
                case 6:
                    texteMois = "Juin";
                    break;
                case 7:
                    texteMois = "Juillet";
                    break;
                case 8:
                    texteMois = "Août";
                    break;
                case 9:
                    texteMois = "Septembre";
                    break;
                case 10:
                    texteMois = "Octobre";
                    break;
                case 11:
                    texteMois = "Novembre";
                    break;
                case 12:
                    texteMois = "Décembre";
                    break;
                default:
                    texteMois = string.Empty;
                    break;
            }
            return texteMois;
        }

        private int getMoisIndex(string mois)
        {
            switch (mois)
            {
                case "Janvier":
                    return 1;
                case "Février":
                    return 2;
                case "Mars":
                    return 3;
                case "Avril":
                    return 4;
                case "Mai":
                    return 5;
                case "Juin":
                    return 6;
                case "Juillet":
                    return 7;
                case "Août":
                    return 8;
                case "Septembre":
                    return 9;
                case "Octobre":
                    return 10;
                case "Novembre":
                    return 11;
                case "Décembre":
                    return 12;
                default:
                    return -1; // Pour connaître s'il y a une erreur
            }
        }


        private void cbAbonnementsPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ignore les changements provoqués par le remplissage de la liste
            if (chargementPeriodeAbonnements) return;

            if (rbAbonnementsParAnnee.Checked)
            {
                alimenterDataGridAbonnements(1);
                calculerAbonnementsTotauxDeLaPeriode(1);
            }
            if (rbAbonnementsMoisAnneeCourante.Checked)
            {
                alimenterDataGridAbonnements(2);
                calculerAbonnementsTotauxDeLaPeriode(2);
            }
        }

        private void cbPartiesJoueesPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rbPartiesJoueesAnnee.Checked)
            {
                alimenterDataGridPartiesJouees(1);
            }
            if (rbPartiesJoueesMoisAnneeCourante.Checked)
            {
                alimenterDataGridPartiesJouees(2);
            }
            calculerTotauxPartiesJoueesDeLaPeriode(rbPartiesJoueesMoisAnneeCourante.Checked ? 2 : 1);
        }

        private void rbPartiesJoueesAnnee_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbPartiesJoueesAnnee.Checked) return;
            mettreAJourPeriode();
        }

        private void rbPartiesJoueesMoisAnneeCourante_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbPartiesJoueesMoisAnneeCourante.Checked) return;
            mettreAJourPeriode();
        }

        private void cbDepensesPeriode_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ignore les changements provoqués par le remplissage de la liste
            if (chargementPeriodeDepenses) return;

            if (rbDepensesParAnnee.Checked)
            {
                alimenterDataGridDepenses(1);
                calculerDepensesTotaux(1);
            }
            if (rbDepensesMoisAnneeCourante.Checked)
            {
                alimenterDataGridDepenses(2);
                calculerDepensesTotaux(2);
            }
        }

        private void rbDepensesParAnnee_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbDepensesParAnnee.Checked) return;
            rafraichirDepenses();
        }

        private void rbDepensesMoisAnneeCourante_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbDepensesMoisAnneeCourante.Checked) return;
            rafraichirDepenses();
        }

        private void rbPartiesJoueesMoisAnneeCourante_CheckedChanged_1(object sender, EventArgs e)
        {
            if (!rbPartiesJoueesMoisAnneeCourante.Checked) return;
            mettreAJourPeriode();
        }
    }
}