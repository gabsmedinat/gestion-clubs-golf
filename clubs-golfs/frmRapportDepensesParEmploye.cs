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
    public partial class frmRapportDepensesParEmploye : Form
    {
        public frmRapportDepensesParEmploye()
        {
            InitializeComponent();
        }
        private class ItemEmploye
        {
            public int No { get; set; }
            public string Affichage { get; set; }
        }

        private class LigneDepenseEmploye
        {
            public string DateDepense { get; set; }
            public string Employe { get; set; }
            public string IdAbonnement { get; set; }
            public string NomComplet { get; set; }
            public string Service { get; set; }
            public decimal Montant { get; set; }
            public string Remarque { get; set; }
        }
        private void ConfigurerGrille()
        {
            dgDepensesParEmployes.ReadOnly = true;
            dgDepensesParEmployes.AllowUserToAddRows = false;
            dgDepensesParEmployes.AllowUserToDeleteRows = false;
            dgDepensesParEmployes.MultiSelect = false;
            dgDepensesParEmployes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgDepensesParEmployes.AutoGenerateColumns = false;
            dgDepensesParEmployes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgDepensesParEmployes.RowHeadersVisible = false;

            if (dgDepensesParEmployes.Columns.Count == 0)
            {
                dgDepensesParEmployes.Columns.Add("colDate", "Date");
                dgDepensesParEmployes.Columns.Add("colEmploye", "Employé");
                dgDepensesParEmployes.Columns.Add("colAbonnement", "Abonnement");
                dgDepensesParEmployes.Columns.Add("colNomComplet", "Nom complet");
                dgDepensesParEmployes.Columns.Add("colService", "Service");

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
                dgDepensesParEmployes.Columns.Add(colMontant);

                dgDepensesParEmployes.Columns.Add("colRemarque", "Remarque");
            }
        }
        private void ChargerEmployes()
        {
            using (var ctx = new DataClasses1DataContext())
            {
                var employes = (from emp in ctx.Employes
                                join te in ctx.TypesEmploye on emp.NoTypeEmploye equals te.No
                                orderby emp.Nom, emp.Prenom, emp.No
                                select new ItemEmploye
                                {
                                    No = emp.No,
                                    Affichage = emp.Nom + ", " + emp.Prenom + " (" + te.Description + ")"
                                }).ToList();

                cboEmploye.DisplayMember = "Affichage";
                cboEmploye.ValueMember = "No";
                cboEmploye.DataSource = employes;
            }
        }

        private void frmRapportDepensesParEmploye_Load(object sender, EventArgs e)
        {
            ChargerEmployes();
            ChargerRapport();
        }


        private void btnFermer_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAfficher_Click(object sender, EventArgs e)
        {
            ChargerRapport();
        }
        private void ChargerRapport()
        {
            var employeSelectionne = cboEmploye.SelectedItem as ItemEmploye;
            if (employeSelectionne == null)
            {
                RemplirGrille(new List<LigneDepenseEmploye>());
                MettreAJourTotaux(new List<LigneDepenseEmploye>());
                return;
            }

            using (var ctx = new DataClasses1DataContext())
            {
                var donneesBrutes = (from d in ctx.Depenses
                                     join s in ctx.Services on d.NoService equals s.No
                                     join emp in ctx.Employes on s.NoEmploye equals emp.No
                                     join a in ctx.Abonnements on d.IdAbonnement equals a.Id
                                     where emp.No == employeSelectionne.No
                                     orderby d.DateDepense descending, a.Nom, a.Prenom
                                     select new
                                     {
                                         d.DateDepense,
                                         NoEmploye = emp.No,
                                         NomEmploye = emp.Nom,
                                         PrenomEmploye = emp.Prenom,
                                         IdAbonnement = d.IdAbonnement,
                                         NomComplet = a.Nom + ", " + a.Prenom,
                                         Service = s.TypeService,
                                         d.Montant,
                                         Remarque = d.Remarque ?? string.Empty
                                     }).ToList();

                var lignes = donneesBrutes.Select(x => new LigneDepenseEmploye
                {
                    DateDepense = x.DateDepense.ToString("yyyy-MM-dd"),
                    Employe = x.NoEmploye + " - " + x.NomEmploye + ", " + x.PrenomEmploye,
                    IdAbonnement = (x.IdAbonnement ?? string.Empty).Trim(),
                    NomComplet = x.NomComplet,
                    Service = x.Service,
                    Montant = x.Montant,
                    Remarque = x.Remarque
                }).ToList();

                RemplirGrille(lignes);
                MettreAJourTotaux(lignes);
            }
        }

        private void RemplirGrille(List<LigneDepenseEmploye> lignes)
        {
            ConfigurerGrille();

            dgDepensesParEmployes.SuspendLayout();
            dgDepensesParEmployes.Rows.Clear();

            foreach (var ligne in lignes)
            {
                dgDepensesParEmployes.Rows.Add(
                    ligne.DateDepense,
                    ligne.Employe,
                    ligne.IdAbonnement,
                    ligne.NomComplet,
                    ligne.Service,
                    ligne.Montant,
                    ligne.Remarque
                );
            }

            dgDepensesParEmployes.ResumeLayout();
        }

        private void MettreAJourTotaux(List<LigneDepenseEmploye> lignes)
        {
            int nombre = lignes.Count;
            decimal total = lignes.Sum(x => x.Montant);
            decimal moyenne = nombre > 0 ? total / nombre : 0m;

            lblTotalDepenses.Text = "Total des dépenses : " + nombre;
            lblMontantTotal.Text = "Montant total : " + total.ToString("C2");
            lblDepensesMoyenne.Text = "Moyenne : " + moyenne.ToString("C2");
        }
    }
}
