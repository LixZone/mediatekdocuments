namespace MediaTekDocuments.model
{
    public class CommandeDocument
    {
        public string Id { get; set; }          // ID de la commande
        public string IdLivreDvd { get; set; }  // ID du livre ou DVD concerné
        public int NbExemplaire { get; set; }   // Nombre d’exemplaires commandés

        public CommandeDocument(string id, string idLivreDvd, int nbExemplaire)
        {
            Id = id;
            IdLivreDvd = idLivreDvd;
            NbExemplaire = nbExemplaire;
        }
    }
}