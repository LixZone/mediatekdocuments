using System.Collections.Generic;
using MediaTekDocuments.model;
using MediaTekDocuments.dal;
using System;
using System.Linq;

namespace MediaTekDocuments.controller
{
    /// <summary>
    /// Contrôleur lié à FrmMediatek
    /// </summary>
    public class FrmMediatekController
    {
        /// <summary>
        /// Objet d'accès aux données
        /// </summary>
        private readonly Access access;

        /// <summary>
        /// Récupération de l'instance unique d'accès aux données
        /// </summary>
        public FrmMediatekController()
        {
            access = Access.GetInstance();
        }

        /// <summary>
        /// getter sur la liste des genres
        /// </summary>
        /// <returns>Liste d'objets Genre</returns>
        public List<Categorie> GetAllGenres()
        {
            return access.GetAllGenres();
        }

        /// <summary>
        /// getter sur la liste des livres
        /// </summary>
        /// <returns>Liste d'objets Livre</returns>
        public List<Livre> GetAllLivres()
        {
            return access.GetAllLivres();
        }

        /// <summary>
        /// getter sur la liste des Dvd
        /// </summary>
        /// <returns>Liste d'objets dvd</returns>
        public List<Dvd> GetAllDvd()
        {
            return access.GetAllDvd();
        }

        /// <summary>
        /// getter sur la liste des revues
        /// </summary>
        /// <returns>Liste d'objets Revue</returns>
        public List<Revue> GetAllRevues()
        {
            return access.GetAllRevues();
        }

        /// <summary>
        /// getter sur les rayons
        /// </summary>
        /// <returns>Liste d'objets Rayon</returns>
        public List<Categorie> GetAllRayons()
        {
            return access.GetAllRayons();
        }

        /// <summary>
        /// getter sur les publics
        /// </summary>
        /// <returns>Liste d'objets Public</returns>
        public List<Categorie> GetAllPublics()
        {
            return access.GetAllPublics();
        }

        /// <summary>
        /// getter sur les suivis
        /// </summary>
        /// <returns>Liste d'objets Suivi</returns>
        public List<Categorie> GetAllSuivis()
        {
            return access.GetAllSuivis();
        }

        /// <summary>
        /// getter sur les etats
        /// </summary>
        /// <returns>Liste d'objets etat</returns>
        public List<Categorie> GetAllEtats()
        {
            return access.GetAllEtats();
        }

        /// <summary>
        /// getter sur les commandes
        /// </summary>
        /// <returns>Liste d'objets Commande</returns>
        public List<CommandeDocument> GetAllCommandes()
        {
            return access.GetAllCommandes();
        }


        /// <summary>
        /// getter sur les abonnements
        /// </summary>
        /// <returns>Liste d'objets Abonnement</returns>
        public List<Abonnement> GetAllAbonnements()
        {
            return access.GetAllAbonnements();
        }


        /// <summary>
        /// récupère les exemplaires d'une revue
        /// </summary>
        /// <param name="idDocuement">id de la revue concernée</param>
        /// <returns>Liste d'objets Exemplaire</returns>
        public List<Exemplaire> GetExemplairesRevue(string idDocuement)
        {
            return access.GetExemplairesRevue(idDocuement);
        }

        /// <summary>
        /// Crée un exemplaire d'une revue dans la bdd
        /// </summary>
        /// <param name="exemplaire">L'objet Exemplaire concerné</param>
        /// <returns>True si la création a pu se faire</returns>
        public bool CreerExemplaire(Exemplaire exemplaire)
        {
            return access.CreerExemplaire(exemplaire);
        }

        /// <summary>
        /// Modifie l'état d'un exemplaire en base de données
        /// </summary>
        /// <param name="exemplaire">exemplaire</param>
        /// <returns>true si la modification a réussi</returns>
        public bool ModifierEtatExemplaire(Exemplaire exemplaire)
        {
            return access.ModifierEtatExemplaire(exemplaire);
        }

        /// <summary>
        /// Supprime un exemplaire en base de données
        /// </summary>
        /// <param name="idDocument">id du document auquel appartient l'exemplaire</param>
        /// <param name="numero">numéro de l'exemplaire à supprimer</param>
        /// <returns>true si la suppression a réussi</returns>
        public bool SupprimerExemplaire(string idDocument, int numero)
        {
            return access.SupprimerExemplaire(idDocument, numero);
        }

        /// <summary>
        /// Crée un livre dans la bdd
        /// </summary>
        /// <param name="livre">L'objet Livre concerné</param>
        /// <returns>True si la création a pu se faire</returns>
        public bool CreerLivre(Livre livre)
        {
            return access.AjouterDocument(livre, "livre");
        }

        /// <summary>
        /// Crée un dvd dans la bdd
        /// </summary>
        /// <param name="dvd">L'objet Dvd concerné</param>
        /// <returns>True si la création a pu se faire</returns>
        public bool CreerDvd(Dvd dvd)
        {
            return access.AjouterDocument(dvd, "dvd");
        }

        /// <summary>
        /// Crée une revue dans la bdd
        /// </summary>
        /// <param name="revue">L'objet Revue concerné</param>
        /// <returns>True si la création a pu se faire</returns>
        public bool CreerRevue(Revue revue)
        {
            return access.AjouterDocument(revue, "revue");
        }

        /// <summary>
        /// Modifier un livre dans la bdd
        /// </summary>
        /// <param name="livre">L'objet Livre concerné</param>
        /// <returns>True si la modification a pu se faire</returns>
        public bool ModifierLivre(Livre livre)
        {
            return access.ModifierDocument(livre, "livre");
        }

        /// <summary>
        /// Modifier un dvd dans la bdd
        /// </summary>
        /// <param name="dvd">L'objet Dvd concerné</param>
        /// <returns>True si la modification a pu se faire</returns>
        public bool ModifierDvd(Dvd dvd)
        {
            return access.ModifierDocument(dvd, "dvd");
        }

        /// <summary>
        /// Modifier une revue dans la bdd
        /// </summary>
        /// <param name="revue">L'objet Revue concerné</param>
        /// <returns>True si la modification a pu se faire</returns>
        public bool ModifierRevue(Revue revue)
        {
            return access.ModifierDocument(revue, "revue");
        }

        /// <summary>
        /// Supprimer un livre dans la bdd
        /// </summary>
        /// <param name="livre">L'objet Livre concerné</param>
        /// <returns>True si la suppression a pu se faire</returns>
        public bool SupprimerLivre(Livre livre)
        {
            return access.SupprimerDocument(livre.Id, "livre");
        }

        /// <summary>
        /// Supprimer un dvd dans la bdd
        /// </summary>
        /// <param name="dvd">L'objet Dvd concerné</param>
        /// <returns>True si la suppression a pu se faire</returns>
        public bool SupprimerDvd(Dvd dvd)
        {
            return access.SupprimerDocument(dvd.Id, "dvd");
        }

        /// <summary>
        /// Supprimer une revue dans la bdd
        /// </summary>
        /// <param name="revue">L'objet Revue concerné</param>
        /// <returns>True si la suppression a pu se faire</returns>
        public bool SupprimerRevue(Revue revue)
        {
            return access.SupprimerDocument(revue.Id, "revue");
        }

        /// <summary>
        /// Crée une commande livre dans la bdd
        /// </summary>
        /// <param name="livre">L'objet commande document concerné</param>
        /// <returns>True si la création a pu se faire</returns>
        public bool CreerCommandeLivre(CommandeDocument livre)
        {
            return access.AjouterCommande(livre, "livre");
        }

        /// <summary>
        /// Crée une commande dvd dans la bdd
        /// </summary>
        /// <param name="dvd">L'objet commande document concerné</param>
        /// <returns>True si la création a pu se faire</returns>
        public bool CreerCommandeDvd(CommandeDocument dvd)
        {
            return access.AjouterCommande(dvd, "dvd");
        }

        /// <summary>
        /// Crée un abonnement revue dans la bdd
        /// </summary>
        /// <param name="revue">L'objet Abonnement concerné</param>
        /// <returns>True si la création a pu se faire</returns>
        public bool CreerCommandeRevue(Abonnement revue)
        {
            return access.AjouterAbonnement(revue);
        }

        /// <summary>
        /// Modifier le suivi d'une commande dans la bdd
        /// </summary>
        /// <param name="idCommande">L'objet idCommande concerné</param>
        /// <param name="nouveauSuivi">L'objet suivi concerné</param>
        /// <returns>True si la création a pu se faire</returns>
        public bool ModifierSuiviCommande(string idCommande, string nouveauSuivi)
        {
            return access.ModifierSuiviCommande(idCommande, nouveauSuivi);
        }

        /// <summary>
        /// Supprimer une commande dans la bdd
        /// </summary>
        /// <param name="commande">L'objet commande concerné</param>
        /// <returns>True si la suppression a pu se faire</returns>
        public bool SupprimerCommande(CommandeDocument commande)
        {
            return access.SupprimerCommande(commande);
        }

        /// <summary>
        /// Supprimer un abonnement dans la bdd
        /// </summary>
        /// <param name="commande">L'objet commande concerné</param>
        /// <returns>True si la suppression a pu se faire</returns>
        public bool SupprimerAbonnement(Abonnement commande)
        {
            return access.SupprimerAbonnement(commande);
        }

        /// <summary>
        /// Abonnements qui se terminent dans les 30 prochains jours.
        /// </summary>
        /// <returns>abonnements qui finissent bientôt</returns>
        public List<Abonnement> GetAbonnementsFinProche()
        {
            return FiltrerFinProche(GetAllAbonnements(), DateTime.Today);
        }

        /// <summary>
        /// Garde les abonnements qui finissent entre aujourd'hui et aujourd'hui + 30 jours,
        /// triés par date de fin. Méthode séparée pour pouvoir la tester sans l'API.
        /// </summary>
        /// <param name="abonnements">liste complète des abonnements</param>
        /// <param name="aujourdHui">date du jour</param>
        /// <returns>abonnements qui finissent bientôt</returns>
        public static List<Abonnement> FiltrerFinProche(List<Abonnement> abonnements, DateTime aujourdHui)
        {
            DateTime limite = aujourdHui.AddDays(30);
            return abonnements
                .Where(a => a.DateFinAbonnement >= aujourdHui && a.DateFinAbonnement <= limite)
                .OrderBy(a => a.DateFinAbonnement)
                .ToList();
        }

        /// <summary>
        /// Authentifier un utilisateur avec son login et son mot de passe.
        /// </summary>
        /// <param name="login">login saisi</param>
        /// <param name="pwd">mot de passe saisi</param>
        /// <returns>Objet Utilisateur si authentification réussie sinon null</returns>
        public Utilisateur ControlerAuthentification(string login, string pwd)
        {
            return access.GetUtilisateur(login, pwd);
        }
    }
}
