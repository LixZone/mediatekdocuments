using System;

namespace MediaTekDocuments.model
{
    public class CommandeDocument : Commande
    {
        public string Id { get; set; }          // ID de la commande
        public string IdLivreDvd { get; set; }  // ID du livre ou DVD concerné
        public string IdSuivi { get; set; }  // ID suivi
        public string Suivi { get; set; }  // Libelle suivi
        public int NbExemplaire { get; set; }   // Nombre d’exemplaires commandés

        public CommandeDocument(string id, string idLivreDvd, string idSuivi, string suivi, int nbExemplaire, DateTime dateCommande, double montant)
            : base(id, dateCommande, montant)
        {
            Id = id;
            IdLivreDvd = idLivreDvd;
            IdSuivi = idSuivi;
            Suivi = suivi;
            NbExemplaire = nbExemplaire;
        }
    }
}