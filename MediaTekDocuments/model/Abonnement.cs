using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaTekDocuments.model
{
    public class Abonnement : Commande
    {
        public string Id { get; set; }          // ID de la commande
        public string IdRevue { get; set; }  // ID du livre ou DVD concerné
        public DateTime DateFinAbonnement { get; set; }

        public Abonnement(string id, string idRevue, DateTime dateFinAbonnement, DateTime dateCommande, double montant)
            : base(id, dateCommande, montant)
        {
            Id = id;
            IdRevue = idRevue;
            DateFinAbonnement = dateFinAbonnement;
        }
    }
}
