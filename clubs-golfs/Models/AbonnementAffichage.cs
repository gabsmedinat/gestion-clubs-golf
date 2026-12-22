using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clubs_golfs.Models
{
    public class AbonnementAffichage
    {
        public string NoAbonnement { get; set; }
        public string Abonne { get; set; }
        public DateTime Inscription { get; set; }
        public DateTime? Renouvellement { get; set; }
        public string Active { get; set; }
    }
}
