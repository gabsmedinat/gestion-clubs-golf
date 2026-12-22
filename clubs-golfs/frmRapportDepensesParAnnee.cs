using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace clubs_golfs
{
    public partial class frmRapportDepensesParAnnee : Form
    {
        private class LigneDepenseAnnee
        {
            public string DateDepense { get; set; }
            public string IdAbonnement { get; set; }
            public string NomComplet { get; set; }
            public string Service { get; set; }
            public string Employe { get; set; }
            public decimal Montant { get; set; }
            public string Remarque { get; set; }
        }

        public frmRapportDepensesParAnnee()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void frmRapportDepensesParAnnee_Load(object sender, EventArgs e)
        {
            RemplirAnnees();
            ChargerRapport();
        }

        private void ConfigurerGrille()
        {
            dgDepensesParAnnee.ReadOnly = true;
            dgDepensesParAnnee.AllowUserToAddRows = false;
            dgDepensesParAnnee.AllowUserToDeleteRows = false;
            dgDepensesParAnnee.MultiSelect = false;
            dgDepensesParAnnee.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgDepensesParAnnee.AutoGenerateColumns = false;
            dgDepensesParAnnee.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgDepensesParAnnee.RowHeadersVisible = false;

            if (dgDepensesParAnnee.Columns.Count == 0)
            {
                dgDepensesParAnnee.Columns.Add("colDate", "Date");
                dgDepensesParAnnee.Columns.Add("colAbonnement", "Abonnement");
                dgDepensesParAnnee.Columns.Add("colNomComplet", "Nom complet");
                dgDepensesParAnnee.Columns.Add("colService", "Service");
                dgDepensesParAnnee.Columns.Add("colEmploye", "Employé");

                var colMontant = new DataGridViewTextBoxColumn
                {
                    Name = "colMontant",
                    HeaderText = "Montant",
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "C2"
                    }
                };
                dgDepensesParAnnee.Columns.Add(colMontant);

                dgDepensesParAnnee.Columns.Add("colRemarque", "Remarque");
            }
        }

        private void RemplirAnnees()
        {
            cboAnnee.Items.Clear();

            using (var ctx = new DataClasses1DataContext())
            {
                var annees = ctx.Depenses
                    .Select(d => d.DateDepense.Year)
                    .Distinct()
                    .OrderByDescending(y => y)
                    .ToList();

                if (annees.Count == 0)
                {
                    annees.Add(DateTime.Today.Year);
                }

                foreach (int an in annees)
                {
                    cboAnnee.Items.Add(an);
                }

                cboAnnee.SelectedIndex = 0;
            }
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            ChargerRapport();
        }

        private void ChargerRapport()
        {
            if (cboAnnee.SelectedItem == null)
            {
                return;
            }

            int anneeCible = (int)cboAnnee.SelectedItem;

            using (var ctx = new DataClasses1DataContext())
            {
                var donneesBrutes = (from d in ctx.Depenses
                                     join s in ctx.Services on d.NoService equals s.No
                                     join emp in ctx.Employes on s.NoEmploye equals emp.No
                                     join a in ctx.Abonnements on d.IdAbonnement equals a.Id
                                     where d.DateDepense.Year == anneeCible
                                     orderby d.DateDepense descending, a.Nom, a.Prenom
                                     select new
                                     {
                                         d.DateDepense,
                                         IdAbonnement = d.IdAbonnement,
                                         NomComplet = a.Nom + ", " + a.Prenom,
                                         Service = s.TypeService,
                                         NomEmploye = emp.Nom,
                                         PrenomEmploye = emp.Prenom,
                                         d.Montant,
                                         Remarque = d.Remarque ?? string.Empty
                                     }).ToList();

                var lignes = donneesBrutes.Select(x => new LigneDepenseAnnee
                {
                    DateDepense = x.DateDepense.ToString("yyyy-MM-dd"),
                    IdAbonnement = (x.IdAbonnement ?? string.Empty).Trim(),
                    NomComplet = x.NomComplet,
                    Service = x.Service,
                    Employe = x.PrenomEmploye + " " + x.NomEmploye,
                    Montant = x.Montant,
                    Remarque = x.Remarque
                }).ToList();

                int nombre = lignes.Count;
                decimal total = lignes.Sum(x => x.Montant);
                decimal moyenne = nombre > 0 ? total / nombre : 0m;

                lblNombreDepenses.Text = "Nombre de dépenses : " + nombre;
                lblMoyenneDepenses.Text = "Moyenne des dépenses : " + moyenne.ToString("C2");
                lblMontantTotal.Text = "Montant total des dépenses : " + total.ToString("C2");


                RemplirGrille(lignes);
                //MettreAJourTotaux(lignes);
            }
        }

        private void RemplirGrille(List<LigneDepenseAnnee> lignes)
        {
            ConfigurerGrille();

            dgDepensesParAnnee.SuspendLayout();
            dgDepensesParAnnee.Rows.Clear();

            foreach (var ligne in lignes)
            {
                dgDepensesParAnnee.Rows.Add(
                    ligne.DateDepense,
                    ligne.IdAbonnement,
                    ligne.NomComplet,
                    ligne.Service,
                    ligne.Employe,
                    ligne.Montant,
                    ligne.Remarque
                );
            }

            dgDepensesParAnnee.ResumeLayout();
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}