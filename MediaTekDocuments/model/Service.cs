using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaTekDocuments.model
{
    public class Service
    {
        /// <summary>
        /// Identifiant du service
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Libellé du service (ex : "Administratif", "Prêts", "Culture", "Administrateur")
        /// </summary>
        public string Nom { get; set; }

        public Service(string id, string nom)
        {
            Id = id;
            Nom = nom;
        }
    }
}
