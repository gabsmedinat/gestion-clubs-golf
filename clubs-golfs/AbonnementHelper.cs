using System;
using System.Collections.Generic;
using System.Linq;

namespace clubs_golfs
{
    public class ItemAbonnement
    {
        public string Id { get; set; }
        public string NomComplet { get; set; }
        public string Affichage { get; set; }
    }

    public static class AbonnementHelper
    {
        public static List<ItemAbonnement> RechercherAbonnements(string filtre = "")
        {
            using (var ctx = new DataClasses1DataContext())
            {
                var liste = (from a in ctx.Abonnements
                             join t in ctx.TypesAbonnement on a.NoTypeAbonnement equals t.No
                             orderby a.Nom, a.Prenom, a.Id
                             select new ItemAbonnement
                             {
                                 Id = a.Id,
                                 NomComplet = a.Prenom + " " + a.Nom,
                                 Affichage = a.Id + " - " + a.Prenom + " " + a.Nom + " (#" + t.No + " - " + t.Description + ")"
                             }).ToList();

                string terme = (filtre ?? string.Empty).Trim().ToLower();
                if (string.IsNullOrEmpty(terme))
                    return liste;

                return liste.Where(x =>
                    x.Id.ToLower().Contains(terme) ||
                    x.NomComplet.ToLower().Contains(terme)).ToList();
            }
        }
    }
}