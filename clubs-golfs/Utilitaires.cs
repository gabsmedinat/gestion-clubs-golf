
using clubs_golfs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Svg;
using System.Drawing;
using System.IO;

public class Utilitaires
{
    DataClasses1DataContext monDataContext = new DataClasses1DataContext();

    public static int CalculerAge(DateTime dateNaissance, DateTime dateReference)
    {
        int age = dateReference.Year - dateNaissance.Year;

        if (dateNaissance.Date > dateReference.AddYears(-age))
            age--;

        return age;
    }

    public static DateTime ObtenirDateReference(DateTime dateAbonnementInitial, DateTime? dernierReab)
    {
        return dernierReab.HasValue && dernierReab.Value.Date > dateAbonnementInitial.Date
            ? dernierReab.Value.Date
            : dateAbonnementInitial.Date;
    }

    public static string FormaterCodePostal(string cp)
    {
        if (string.IsNullOrWhiteSpace(cp))
            return string.Empty;

        string clean = new string(cp.Where(char.IsLetterOrDigit).ToArray()).ToUpper();

        return clean.Length == 6
            ? $"{clean.Substring(0, 3)} {clean.Substring(3, 3)}"
            : cp;
    }

    public static string FormaterTelephone(string digits)
    {
        if (string.IsNullOrWhiteSpace(digits))
            return string.Empty;

        string clean = new string(digits.Where(char.IsDigit).ToArray());

        return clean.Length == 10
            ? $"({clean.Substring(0, 3)}) {clean.Substring(3, 3)}-{clean.Substring(6, 4)}"
            : digits;
    }

    public void chargerProvinces(ComboBox combo)
    {
        var provinces = (from p in monDataContext.Provinces
                         orderby p.Nom
                         select new { p.Id, p.Nom }).ToList();

        combo.DataSource = provinces;
        combo.ValueMember = "Id";
        combo.DisplayMember = "Nom";
        combo.SelectedValue = "QC";
    }

    public class OptionSexe
    {
        public string Code { get; set; }
        public string Libelle { get; set; }
    }

    public static void ChargerComboSexe(ComboBox combo)
    {
        combo.DataSource = new List<OptionSexe>
        {
            new OptionSexe { Code = "H", Libelle = "Homme" },
            new OptionSexe { Code = "F", Libelle = "Femme" }
        };

        combo.DisplayMember = "Libelle";
        combo.ValueMember = "Code";
    }

    public void ChargerTypesAbonnement(ComboBox cbo)
    {
        var types = (from t in monDataContext.TypesAbonnement
                     orderby t.No
                     select new
                     {
                         t.No,
                         Affichage = t.No + " - " + t.Description
                     }).ToList();

        cbo.DataSource = types;
        cbo.ValueMember = "No";
        cbo.DisplayMember = "Affichage";
    }

    public static bool TryObtenirNoType(out int noType, ComboBox cbo)
    {
        noType = 0;

        return cbo.SelectedValue != null &&
               int.TryParse(cbo.SelectedValue.ToString(), out noType);
    }

    public void AppliquerCasSelonType(
        ComboBox cbo,
        GroupBox grpConjoint,
        GroupBox grpEnfants,
        DataGridView dgEnfants,
        NumericUpDown nudNbEnfants)
    {
        if (!TryObtenirNoType(out int noType, cbo))
            return;

        var typeSelectionne = monDataContext.TypesAbonnement
            .FirstOrDefault(t => t.No == noType);

        if (typeSelectionne == null)
            return;

        bool afficherConjoint = typeSelectionne.No >= 3;
        bool afficherEnfants = typeSelectionne.No >= 4;

        grpConjoint.Visible = grpConjoint.Enabled = afficherConjoint;
        grpEnfants.Visible = grpEnfants.Enabled = afficherEnfants;

        if (!afficherEnfants)
        {
            dgEnfants.DataSource = null;
            nudNbEnfants.Value = nudNbEnfants.Minimum;
            return;
        }

        if (typeSelectionne.No == 4)
        {
            nudNbEnfants.Minimum = nudNbEnfants.Maximum = nudNbEnfants.Value = 1;
            nudNbEnfants.Enabled = false;
        }
        else if (typeSelectionne.No == 5)
        {
            nudNbEnfants.Minimum = nudNbEnfants.Maximum = nudNbEnfants.Value = 2;
            nudNbEnfants.Enabled = false;
        }
        else if (typeSelectionne.No == 6)
        {
            nudNbEnfants.Minimum = 3;
            nudNbEnfants.Maximum = 9;

            if (nudNbEnfants.Value < 3)
                nudNbEnfants.Value = 3;

            nudNbEnfants.Enabled = true;
        }
    }
    // Vrai si le mot de passe saisi correspond au hash enregistré dans la BDD
    public static bool VerifierMotDePasse(string motDePasseSaisi, string hashBdd)
    {
        if (string.IsNullOrEmpty(motDePasseSaisi) || string.IsNullOrEmpty(hashBdd))
            return false;

        try
        {
            return BCrypt.Net.BCrypt.Verify(motDePasseSaisi, hashBdd);
        }
        catch (Exception)
        {
            return false;   // hash invalide dans la BDD
        }
    }
    public static string HasherMotDePasse(string motDePasse)
    {
        return BCrypt.Net.BCrypt.HashPassword(motDePasse, 10);
    }
    public Bitmap ChargerIconeSvg(string chemin, int largeur, int hauteur)
    {
        SvgDocument svg = SvgDocument.Open(chemin);
        return svg.Draw(largeur, hauteur);
    }


}