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
    public partial class frmRapportDepensesParAbonnement : Form
    {
        public frmRapportDepensesParAbonnement()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        private void RemplirAbonnements()
        {
            cboAbonnement.DisplayMember = "Affichage";
            cboAbonnement.ValueMember = "Id";
            cboAbonnement.DataSource = AbonnementHelper.RechercherAbonnements();
        }

        private void frmRapportDepensesParAbonnement_Load(object sender, EventArgs e)
        {
            RemplirAbonnements();
            ChargerRapport();
            

        }

        /*private class LigneDepenseAbonnement
        {
            public string DateDepense { get; set; }
            public string Membre { get; set; }
            public string Service { get; set; }
            public string Employe { get; set; }
            public decimal Montant { get; set; }
            public string Remarque { get; set; }
        }*/

        private void ConfigurerGrille()
        {
            dgDepensesParAbonnement.ReadOnly = true;
            dgDepensesParAbonnement.AllowUserToAddRows = false;
            dgDepensesParAbonnement.AllowUserToDeleteRows = false;
            dgDepensesParAbonnement.MultiSelect = false;
            dgDepensesParAbonnement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgDepensesParAbonnement.AutoGenerateColumns = false;
            dgDepensesParAbonnement.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgDepensesParAbonnement.RowHeadersVisible = false;

            if (dgDepensesParAbonnement.Columns.Count == 0)
            {
                dgDepensesParAbonnement.Columns.Add("colDate", "Date");
                dgDepensesParAbonnement.Columns.Add("colMembre", "Membre / Dépendant");
                dgDepensesParAbonnement.Columns.Add("colService", "Service");
                dgDepensesParAbonnement.Columns.Add("colEmploye", "Employé");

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
                dgDepensesParAbonnement.Columns.Add(colMontant);

                dgDepensesParAbonnement.Columns.Add("colRemarque", "Remarque");
            }
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            ChargerRapport();
        }

        private void ChargerRapport()
        {
            var abonnementSelectionne = cboAbonnement.SelectedItem as ItemAbonnement;
            if (abonnementSelectionne == null)
            {
                return;
            }

            string idAbo = abonnementSelectionne.Id.Trim();

            using (var ctx = new DataClasses1DataContext())
            {
                var donneesBrutes = (from d in ctx.Depenses
                                     join s in ctx.Services on d.NoService equals s.No
                                     join emp in ctx.Employes on s.NoEmploye equals emp.No
                                     where d.IdAbonnement.Trim() == idAbo
                                     orderby d.DateDepense descending
                                     select new
                                     {
                                         d.DateDepense,
                                         IdAbonnement = d.IdAbonnement,
                                         Service = s.TypeService,
                                         NomEmploye = emp.Nom,
                                         PrenomEmploye = emp.Prenom,
                                         d.Montant,
                                         Remarque = d.Remarque ?? string.Empty
                                     }).ToList();

                var lignes = donneesBrutes.Select(x => new LigneDepenseAbonnement
                {
                    DateDepense = x.DateDepense.ToString("yyyy-MM-dd"),
                    Membre = (x.IdAbonnement ?? string.Empty).Trim(),
                    Service = x.Service,
                    Employe = x.PrenomEmploye + " " + x.NomEmploye,
                    Montant = x.Montant,
                    Remarque = x.Remarque
                }).ToList();

                int nombre = lignes.Count;
                decimal total = lignes.Sum(x => x.Montant);
                decimal moyenne = nombre > 0 ? total / nombre : 0m;

                lblNbrDepensesParAbo.Text = "Nombre de dépenses : " + nombre;
                lblMoyenneDepense.Text = "Moyenne des dépenses : " + moyenne.ToString("C2");
                lblTotalDepenses.Text = "Montant total des dépenses : " + total.ToString("C2");

                RemplirGrille(lignes);
            }
        }

        private void RemplirGrille(List<LigneDepenseAbonnement> lignes)
        {
            ConfigurerGrille();

            dgDepensesParAbonnement.SuspendLayout();
            dgDepensesParAbonnement.Rows.Clear();

            foreach (var ligne in lignes)
            {
                dgDepensesParAbonnement.Rows.Add(
                    ligne.DateDepense,
                    ligne.Membre,
                    ligne.Service,
                    ligne.Employe,
                    ligne.Montant,
                    ligne.Remarque
                );
            }

            dgDepensesParAbonnement.ResumeLayout();
        }
    }
}
