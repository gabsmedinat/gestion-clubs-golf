using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace clubs_golfs
{
    public partial class frmAjouterEmploye : Form
    {
        DataClasses1DataContext monDataContext = new DataClasses1DataContext();


      //Les regex   
        string regMotdepasse = @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[^A-Za-z\d]).{8,}$";
        string regChaineDeCaractere = @"^[a-zA-ZÀ-ÿ]+$";
        string regCodePostal = @"^[ABCEGHJ-NPRSTVXY]\d[ABCEGHJ-NPRSTV-Z][ -]?\d[ABCEGHJ-NPRSTV-Z]\d$";
        string regTelephone = @"^\(?[2-9]\d{2}\)?[ .\-]?[2-9]\d{2}[ .\-]?\d{4}$";
        string regNoCivique = @"^[1-9]\d{0,5}([ \-]?[A-Za-z])?$";
        string regNomRue = @"^[A-Za-zÀ-ÿ0-9]+([ '.\-][A-Za-zÀ-ÿ0-9]+)*$";
        public frmAjouterEmploye()
        {
            InitializeComponent();
        }

        private void frmAjouterEmploye_Load(object sender, EventArgs e)
        {


            //calcule du numero d'employe
            var maxNo = (from t in monDataContext.Employes
                         select t.No).Max();

            var NoEmploye = maxNo + 1;

            txtBoxNumero.Text= NoEmploye.ToString();







             //Pour le comboBox sexe 
             //La création de la liste
             //.ToList() transforme le tableau en List<T>
             var sexes = new[]
            {
                new { Code = "h", Libelle = "Homme" },
                new { Code = "f", Libelle = "Femme" }
            }.ToList();

                cmbSexe.DataSource = sexes;
                cmbSexe.DisplayMember = "Libelle";
                cmbSexe.ValueMember = "Code";






            //Pour le comboBox province
            // Liste des provinces
            var provinces = new[]
            {
                new { Code = "AB", Libelle = "Alberta" },
                new { Code = "BC", Libelle = "Colombie-Britannique" },
                new { Code = "PE", Libelle = "Île-du-Prince-Édouard" },
                new { Code = "MB", Libelle = "Manitoba" },
                new { Code = "NB", Libelle = "Nouveau-Brunswick" },
                new { Code = "NS", Libelle = "Nouvelle-Écosse" },
                new { Code = "NU", Libelle = "Nunavut" },
                new { Code = "ON", Libelle = "Ontario" },
                new { Code = "QC", Libelle = "Québec" },
                new { Code = "SK", Libelle = "Saskatchewan" },
                new { Code = "NL", Libelle = "Terre-Neuve-et-Labrador" },
                new { Code = "NT", Libelle = "Territoires du Nord-Ouest" },
                new { Code = "YT", Libelle = "Yukon" }
            }.ToList();

            cmbProvince.DataSource = provinces;
            cmbProvince.DisplayMember = "Libelle";
            cmbProvince.ValueMember = "Code";






            //Pour le comboBox typesEmployes
            //les données proviennent de la table TypeEmployes 
            var typesEmploye = (from t in monDataContext.TypesEmploye
                                orderby t.Description
                                select new
                                {
                                    t.No,
                                    t.Description
                                }).ToList();

            cmbTypeEmploye.DataSource = typesEmploye;
            cmbTypeEmploye.DisplayMember = "Description";
            cmbTypeEmploye.ValueMember = "No";

        }



        //validation du mot de passe                         exemple:Golf2024!
        private void txtBoxMdp_Validating(object sender, CancelEventArgs e)
        {
            var mdpSaisie = txtBoxMdp.Text.Trim();
            if (Regex.IsMatch(mdpSaisie, regMotdepasse))
            {
                e.Cancel = false;  // débloque
                errMessage.SetError(txtBoxMdp, "");   // efface l'erreur
            }
            else
            {
                e.Cancel = true;   // bloque : le curseur reste dans le TextBox
                errMessage.SetError(txtBoxMdp, "Le mot de passe doit contenir au moins 8 caractères, une lettre, un chiffre et un caractère spécial.");

            }

        }




        //validation du nom 
        private void txtBoxNom_Validating(object sender, CancelEventArgs e)
        {
            var nomSaisie = txtBoxNom.Text.Trim();
            if (Regex.IsMatch(nomSaisie, regChaineDeCaractere))
            {
                e.Cancel = false;  // débloque
                errMessage.SetError(txtBoxNom, "");   // efface l'erreur
            }
            else
            {
                 e.Cancel = true;   // bloque : le curseur reste dans le TextBox
                errMessage.SetError(txtBoxNom, "Le nom saisie n'est pas valide");
            }
        }




        //validation du prenom
        private void txtBoxPrenom_Validating(object sender, CancelEventArgs e)
        {
            var prenomSaisie = txtBoxPrenom.Text.Trim();
            if (Regex.IsMatch(prenomSaisie, regChaineDeCaractere))
            {
                e.Cancel = false;  // débloque
                errMessage.SetError(txtBoxPrenom, "");   // efface l'erreur
            }
            else
            {
                e.Cancel = true;   // bloque : le curseur reste dans le TextBox
                errMessage.SetError(txtBoxPrenom, "Le prénom saisie n'est pas valide");
            }
        }



        //validation de la ville
        private void txtBoxVille_Validating(object sender, CancelEventArgs e)
        {

            var villeSaisie = txtBoxVille.Text.Trim();
            if (Regex.IsMatch(villeSaisie, regChaineDeCaractere))
            {
                e.Cancel = false;  // débloque
                errMessage.SetError(txtBoxVille, "");   // efface l'erreur
            }
            else
            {
                e.Cancel = true;   // bloque : le curseur reste dans le TextBox
                errMessage.SetError(txtBoxVille, "La ville saisie n'est pas valide");
            }
        }





        //validation du code postal    exemple: H2X 1Y4 ou H2X1Y4
        private void txtBoxCodePostal_Validating(object sender, CancelEventArgs e)
        {
            var codePostalSaisie = txtBoxCodePostal.Text.Trim();
            if (Regex.IsMatch(codePostalSaisie, regCodePostal))
            {
                e.Cancel = false;  // débloque
                errMessage.SetError(txtBoxCodePostal, "");   // efface l'erreur
            }
            else
            {
                e.Cancel = true;   // bloque : le curseur reste dans le TextBox
                errMessage.SetError(txtBoxCodePostal, "Le code postal saisie n'est pas valide");
            }

        }



        //validation numero de telephone         exemple: 514 555-1234
        private void txtBoxTelephone_Validating(object sender, CancelEventArgs e)
        {

            var telephoneSaisie = txtBoxTelephone.Text.Trim();
            if (Regex.IsMatch(telephoneSaisie, regTelephone))
            {
                e.Cancel = false;  // débloque
                errMessage.SetError(txtBoxTelephone, "");   // efface l'erreur
            }
            else
            {
                e.Cancel = true;   // bloque : le curseur reste dans le TextBox
                errMessage.SetError(txtBoxTelephone, "Numéro de téléphone invalide");
            }

        }


        //validation du numéro civique 
        private void txtBoxNoCivique_Validating(object sender, CancelEventArgs e)
        {

            var noCiviqueSaisie = txtBoxNoCivique.Text.Trim();
            if (Regex.IsMatch(noCiviqueSaisie, regNoCivique))
            {
                e.Cancel = false;  // débloque
                errMessage.SetError(txtBoxNoCivique, "");   // efface l'erreur
            }
            else
            {
                e.Cancel = true;   // bloque : le curseur reste dans le TextBox
                errMessage.SetError(txtBoxNoCivique, "Numéro civique invalide");
            }

        }

        private void txtBoxRue_Validating(object sender, CancelEventArgs e)
        {

        }









    }
}
