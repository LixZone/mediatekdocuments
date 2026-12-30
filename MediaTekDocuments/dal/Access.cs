using System;
using System.Collections.Generic;
using MediaTekDocuments.model;
using MediaTekDocuments.manager;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.Configuration;
using Serilog;

namespace MediaTekDocuments.dal
{
    /// <summary>
    /// Classe d'accès aux données
    /// </summary>
    public class Access
    {
        /// <summary>
        /// instance unique de la classe
        /// </summary>
        private static Access instance = null;
        /// <summary>
        /// instance de ApiRest pour envoyer des demandes vers l'api et recevoir la réponse
        /// </summary>
        private readonly ApiRest api = null;
        /// <summary>
        /// méthode HTTP pour select
        /// </summary>
        private const string GET = "GET";
        /// <summary>
        /// méthode HTTP pour insert
        /// </summary>
        private const string POST = "POST";
        /// <summary>
        /// méthode HTTP pour update
        private const string PUT = "PUT";        
        /// <summary>
        /// méthode HTTP pour delete
        private const string DELETE = "DELETE";

        // id des étapes de suivi, comme dans la table "suivi"
        private const string SUIVI_EN_COURS = "1";
        private const string SUIVI_LIVREE = "2";
        private const string SUIVI_REGLEE = "3";
        private const string SUIVI_RELANCEE = "4";

        /// <summary>
        /// Méthode privée pour créer un singleton
        /// initialise l'accès à l'API
        /// </summary>
        private Access()
        {
            string uriApi = ConfigurationManager.AppSettings["ApiUri"];
            string authenticationString = ConfigurationManager.AppSettings["ApiAuthentication"];
            try
            {
                Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Verbose()
                .WriteTo.Console()
                .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();
                api = ApiRest.GetInstance(uriApi, authenticationString);
            }
            catch (Exception e)
            {
                Log.Fatal("Access.Access catch erreur={1}", e.Message);
                Environment.Exit(0);
            }
        }

        /// <summary>
        /// Création et retour de l'instance unique de la classe
        /// </summary>
        /// <returns>instance unique de la classe</returns>
        public static Access GetInstance()
        {
            if(instance == null)
            {
                instance = new Access();
            }
            return instance;
        }

        /// <summary>
        /// Authentifier un utilisateur.
        /// </summary>
        /// <param name="login">login saisi dans le formulaire</param>
        /// <param name="pwd">mot de passe saisi dans le formulaire</param>
        /// <returns>Objet Utilisateur si authentification réussie, null sinon</returns>
        public Utilisateur GetUtilisateur(string login, string pwd)
        {
            try
            {
                string jsonLogin = convertToJson("login", login);
                List<Utilisateur> liste = TraitementRecup<Utilisateur>(GET, "utilisateur/" + jsonLogin, null);

                if (liste == null || liste.Count == 0)
                {
                    Log.Warning("Access.GetUtilisateur : login '{Login}' introuvable.", login);
                    return null;
                }

                Utilisateur utilisateur = liste[0];

                if (!utilisateur.Password.Equals(pwd))
                {
                    Log.Warning("Access.GetUtilisateur : mot de passe incorrect pour '{Login}'.", login);
                    return null;
                }

                List<Service> services = GetAllServices();
                Service srv = services.Find(s => s.Id.Equals(utilisateur.IdService));
                utilisateur.Service = srv != null ? srv.Nom : "";
                Log.Information("Access.GetUtilisateur : '{Login}' authentifié, service '{Service}'.", login, utilisateur.Service);
                return utilisateur;
            }
            catch (Exception e)
            {
                Log.Error("Access.GetUtilisateur : erreur pour '{Login}'. {Message}", login, e.Message);
                return null;
            }
        }

        /// <summary>
        /// Retourne tous les services enregistrés en base de données
        /// </summary>
        /// <returns>Liste d'objets Service</returns>
        public List<Service> GetAllServices()
        {
            return TraitementRecup<Service>(GET, "service", null);
        }

        /// <summary>
        /// Retourne tous les genres à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Genre</returns>
        public List<Categorie> GetAllGenres()
        {
            IEnumerable<Genre> lesGenres = TraitementRecup<Genre>(GET, "genre", null);
            return new List<Categorie>(lesGenres);
        }

        /// <summary>
        /// Retourne tous les rayons à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Rayon</returns>
        public List<Categorie> GetAllRayons()
        {
            IEnumerable<Rayon> lesRayons = TraitementRecup<Rayon>(GET, "rayon", null);
            return new List<Categorie>(lesRayons);
        }

        /// <summary>
        /// Retourne toutes les catégories de public à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Public</returns>
        public List<Categorie> GetAllPublics()
        {
            IEnumerable<Public> lesPublics = TraitementRecup<Public>(GET, "public", null);
            return new List<Categorie>(lesPublics);
        }
        
        /// <summary>
        /// Retourne toutes les catégories de suivis à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Suivi</returns>
        public List<Categorie> GetAllSuivis()
        {
            IEnumerable<Suivi> lesSuivis = TraitementRecup<Suivi>(GET, "suivi", null);
            return new List<Categorie>(lesSuivis);
        }
        
        /// <summary>
        /// Retourne toutes les catégories de suivis à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Suivi</returns>
        public List<Categorie> GetAllEtats()
        {
            IEnumerable<Etat> lesEtats = TraitementRecup<Etat>(GET, "etat", null);
            return new List<Categorie>(lesEtats);
        }

        /// <summary>
        /// Retourne toutes les livres à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Livre</returns>
        public List<Livre> GetAllLivres()
        {
            List<Livre> lesLivres = TraitementRecup<Livre>(GET, "livre", null);
            return lesLivres;
        }

        /// <summary>
        /// Retourne toutes les dvd à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Dvd</returns>
        public List<Dvd> GetAllDvd()
        {
            List<Dvd> lesDvd = TraitementRecup<Dvd>(GET, "dvd", null);
            return lesDvd;
        }

        /// <summary>
        /// Retourne toutes les revues à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets Revue</returns>
        public List<Revue> GetAllRevues()
        {
            List<Revue> lesRevues = TraitementRecup<Revue>(GET, "revue", null);
            return lesRevues;
        }

        /// <summary>
        /// Retourne toutes les commandes à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets commandes</returns>
        public List<CommandeDocument> GetAllCommandes()
        {
            List<CommandeDocument> resultat = new List<CommandeDocument>();
            List<Categorie> lesSuivis = GetAllSuivis();
            List<Commande> lesCommandes = TraitementRecup<Commande>(GET, "commande", null);
            List<CommandeDocument> lesCommandeDocuments = TraitementRecup<CommandeDocument>(GET, "commandedocument", null);
            for (int i = 0; i < lesCommandeDocuments.Count; i++) {
                Commande cmd = lesCommandes.Find(c => c.Id == lesCommandeDocuments[i].Id);
                if (cmd != null)
                {
                    lesCommandeDocuments[i].DateCommande = cmd.DateCommande;
                    lesCommandeDocuments[i].Montant = cmd.Montant;
                    lesCommandeDocuments[i].Suivi = lesSuivis.Find(s => s.Id == lesCommandeDocuments[i].IdSuivi).Libelle;
                    resultat.Add(lesCommandeDocuments[i]);
                }
            }
            return resultat;
        }

        /// <summary>
        /// Retourne tous les abonnements à partir de la BDD
        /// </summary>
        /// <returns>Liste d'objets abonnement</returns>
        public List<Abonnement> GetAllAbonnements()
        {
            List<Abonnement> resultat = new List<Abonnement>();
            List<Commande> lesCommandes = TraitementRecup<Commande>(GET, "commande", null);
            List<Abonnement> lesAbonnements = TraitementRecup<Abonnement>(GET, "abonnement", null);
            for (int i = 0; i < lesAbonnements.Count; i++)
            {
                Commande cmd = lesCommandes.Find(c => c.Id == lesAbonnements[i].Id);
                if (cmd != null)
                {
                    lesAbonnements[i].DateCommande = cmd.DateCommande;
                    lesAbonnements[i].Montant = cmd.Montant;
                    resultat.Add(lesAbonnements[i]);
                }
            }
            return resultat;
        }

        /// <summary>
        /// Retourne les exemplaires d'une revue
        /// </summary>
        /// <param name="idDocument">id de la revue concernée</param>
        /// <returns>Liste d'objets Exemplaire</returns>
        public List<Exemplaire> GetExemplairesRevue(string idDocument)
        {
            String jsonIdDocument = convertToJson("id", idDocument);
            List<Categorie> etats = GetAllEtats();
            List<Exemplaire> lesExemplaires = TraitementRecup<Exemplaire>(GET, "exemplaire/" + jsonIdDocument, null);
            for(int i = 0; i < lesExemplaires.Count; i++)
            {
                lesExemplaires[i].Etat = etats.Find(e => e.Id.Equals(lesExemplaires[i].IdEtat)).Libelle;
            }
            return lesExemplaires;
        }

        /// <summary>
        /// ecriture d'un exemplaire en base de données
        /// </summary>
        /// <param name="exemplaire">exemplaire à insérer</param>
        /// <returns>true si l'insertion a pu se faire (retour != null)</returns>
        public bool CreerExemplaire(Exemplaire exemplaire)
        {
            // seulement les colonnes de la table exemplaire ("Etat" est un libellé, pas une colonne)
            String jsonExemplaire = JsonConvert.SerializeObject(new
            {
                id = exemplaire.Id,
                numero = exemplaire.Numero,
                dateAchat = exemplaire.DateAchat,
                photo = exemplaire.Photo,
                idEtat = exemplaire.IdEtat
            }, new CustomDateTimeConverter());
            try
            {
                List<Exemplaire> liste = TraitementRecup<Exemplaire>(POST, "exemplaire", "champs=" + jsonExemplaire);
                return (liste != null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return false;
        }

        /// <summary>
        /// Modifie l'état d'un exemplaire en base de données
        /// </summary>
        /// <param name="idDocument">id du document (livre, dvd, revue)</param>
        /// <param name="numero">numéro de l'exemplaire</param>
        /// <param name="idEtat">nouvel id d'état</param>
        /// <returns>true si la modification a réussi</returns>
        public bool ModifierEtatExemplaire(Exemplaire exemplaire)
        {
            try
            {
                string jsonEtat = JsonConvert.SerializeObject(new
                { 
                    id = exemplaire.Id,
                    numero = exemplaire.Numero,
                    idEtat = exemplaire.IdEtat,
                    dateAchat = exemplaire.DateAchat.ToString("yyyy-MM-dd"),
                    photo = exemplaire.Photo,
                });
                Log.Debug("Access.ModifierEtatExemplaire : {Json}", jsonEtat);
                List<Exemplaire> liste = TraitementRecup<Exemplaire>(PUT, "exemplaire/" + exemplaire.Id, "champs=" + jsonEtat);
                return liste != null;
            }
            catch (Exception ex)
            {
                Log.Error("Access.ModifierEtatExemplaire : {Message}", ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Supprime un exemplaire en base de données
        /// </summary>
        /// <param name="idDocument">id du document (livre, dvd, revue)</param>
        /// <param name="numero">numéro de l'exemplaire à supprimer</param>
        /// <returns>true si la suppression a réussi</returns>
        public bool SupprimerExemplaire(string idDocument, int numero)
        {
            try
            {
                string jsonExemplaire = JsonConvert.SerializeObject(new 
                { 
                    id = idDocument, 
                    numero = numero 
                });
                List<Exemplaire> liste = TraitementRecup<Exemplaire>(DELETE, "exemplaire/" + jsonExemplaire, null);
                return liste != null;
            }
            catch (Exception ex)
            {
                Log.Error("Access.SupprimerExemplaire : {Message}", ex.Message);
                return false;
            }
        }

        public bool AjouterDocument(Document doc, string type)
        {
            try
            {
                string jsonDoc = JsonConvert.SerializeObject(new
                {
                    id = doc.Id,
                    titre = doc.Titre,
                    image = doc.Image,
                    idgenre = doc.IdGenre,
                    idpublic = doc.IdPublic,
                    idrayon = doc.IdRayon
                });
                var resDoc = TraitementRecup<Document>(POST, "document", "champs=" + jsonDoc);
                if (resDoc == null) return false;

                string jsonSpec = "";
                switch (type.ToLower())
                {
                    case "livre":
                        string jsonLivre = JsonConvert.SerializeObject(new
                        {
                            id = doc.Id
                        });

                        TraitementRecup<Document>(POST, "livres_dvd", "champs=" + jsonLivre);
                        Livre l = (Livre)doc;
                        jsonSpec = JsonConvert.SerializeObject(new
                        {
                            id = l.Id,
                            ISBN = l.Isbn,
                            auteur = l.Auteur,
                            collection = l.Collection
                        });
                        return TraitementRecup<Livre>(POST, "livre", "champs=" + jsonSpec) != null;

                    case "dvd":
                        string jsonDvd = JsonConvert.SerializeObject(new
                        {
                            id = doc.Id
                        });

                        TraitementRecup<Document>(POST, "livres_dvd", "champs=" + jsonDvd);
                        Dvd d = (Dvd)doc;
                        jsonSpec = JsonConvert.SerializeObject(new
                        {
                            id = d.Id,
                            synopsis = d.Synopsis,
                            realisateur = d.Realisateur,
                            duree = d.Duree
                        });
                        return TraitementRecup<Dvd>(POST, "dvd", "champs=" + jsonSpec) != null;

                    case "revue":
                        Revue r = (Revue)doc;
                        jsonSpec = JsonConvert.SerializeObject(new
                        {
                            id = r.Id,
                            periodicite = r.Periodicite,
                            delaiMiseADispo = r.DelaiMiseADispo
                        });
                        return TraitementRecup<Revue>(POST, "revue", "champs=" + jsonSpec) != null;

                    default:
                        return false;
                }
            }
            catch (Exception e)
            {
                Log.Error("Access.AjouterDocument : {Message}", e.Message);
                return false;
            }
        }

        public bool ModifierDocument(Document doc, string type)
        {
            try
            {
                string jsonDoc = JsonConvert.SerializeObject(new
                {
                    titre = doc.Titre,
                    image = doc.Image,
                    idgenre = doc.IdGenre,
                    idpublic = doc.IdPublic,
                    idrayon = doc.IdRayon
                });
                Log.Debug("Access.ModifierDocument id={Id} json={Json}", doc.Id, jsonDoc);

                var resDoc = TraitementRecup<Document>(PUT, "document/" + doc.Id, "champs=" + jsonDoc);

                Console.WriteLine(doc.IdPublic);
                if (resDoc == null) return false;
                string jsonSpec = "";
                switch (type.ToLower())
                {
                    case "livre":
                        Livre l = (Livre)doc;
                        jsonSpec = JsonConvert.SerializeObject(new
                        {
                            ISBN = l.Isbn,
                            auteur = l.Auteur,
                            collection = l.Collection
                        });
                        Console.WriteLine(jsonSpec);
                        return TraitementRecup<Livre>(PUT, "livre/" + l.Id, "champs=" + jsonSpec) != null;

                    case "dvd":
                        Dvd d = (Dvd)doc;
                        jsonSpec = JsonConvert.SerializeObject(new
                        {
                            synopsis = d.Synopsis,
                            realisateur = d.Realisateur,
                            duree = d.Duree
                        });
                        return TraitementRecup<Dvd>(PUT, "dvd/" + d.Id, "champs=" + jsonSpec) != null;

                    case "revue":
                        Revue r = (Revue)doc;
                        jsonSpec = JsonConvert.SerializeObject(new
                        {
                            periodicite = r.Periodicite,
                            delaiMiseADispo = r.DelaiMiseADispo
                        });
                        return TraitementRecup<Revue>(PUT, "revue/" + r.Id, "champs=" + jsonSpec) != null;

                    default: return false;
                }
            }
            catch (Exception e)
            {
                Log.Error("Access.ModifierDocument : {Message}", e.Message);
                return false;
            }
        }

        public bool SupprimerDocument(string id, string type)
        {
            try
            {
                Console.WriteLine(id, type);
                // Vérification des exemplaires
                var exemplaires = TraitementRecup<Exemplaire>(GET, "exemplaire/" + convertToJson("id", id), null);
                if (exemplaires.Count > 0) return false;

                // Vérification des commandes
                var commandes = TraitementRecup<CommandeDocument>(GET, "commandedocument/" + convertToJson("idLivreDvd", id), null);
                if (commandes.Count > 0) return false;

                // Suppression de la table
                switch (type.ToLower())
                {
                    case "livre":
                        TraitementRecup<Livre>(DELETE, "livre/" + convertToJson("id", id), null);
                        TraitementRecup<Livre>(DELETE, "livres_dvd/" + convertToJson("id", id), null);
                        break;
                    case "dvd":
                        TraitementRecup<Dvd>(DELETE, "dvd/" + convertToJson("id", id), null);
                        TraitementRecup<Dvd>(DELETE, "livres_dvd/" + convertToJson("id", id), null);
                        break;
                    case "revue":
                        TraitementRecup<Revue>(DELETE, "revue/" + convertToJson("id", id), null);
                        break;
                }

                // Suppression du document
                return TraitementRecup<Document>(DELETE, "document/" + convertToJson("id", id), null) != null;
            }
            catch (Exception e)
            {
                Log.Error("Access.SupprimerDocument id={Id} : {Message}", id, e.Message);
                return false;
            }
        }

        public bool AjouterCommande(CommandeDocument commande, string type)
        {
            try
            {
                string jsonCommande = JsonConvert.SerializeObject(new
                {
                    id = commande.Id,
                    dateCommande = commande.DateCommande,
                    montant = commande.Montant
                });
                var resCommande = TraitementRecup<Commande>(POST, "commande", "champs=" + jsonCommande);
                if (resCommande == null) return false;

                switch (type.ToLower())
                {
                    case "livre":
                        string jsonCommandeDocumentLivre = JsonConvert.SerializeObject(new
                        {
                            id = commande.Id,
                            nbExemplaire = commande.NbExemplaire,
                            idLivreDvd = commande.IdLivreDvd,
                            idSuivi = commande.IdSuivi
                        });
                        return TraitementRecup<CommandeDocument>(POST, "commandedocument", "champs=" + jsonCommandeDocumentLivre) != null;

                    case "dvd":
                        string jsonCommandeDocumentDvd = JsonConvert.SerializeObject(new
                        {
                            id = commande.Id,
                            nbExemplaire = commande.NbExemplaire,
                            idLivreDvd = commande.IdLivreDvd,
                            idSuivi = commande.IdSuivi
                        });

                        return TraitementRecup<CommandeDocument>(POST, "commandedocument", "champs=" + jsonCommandeDocumentDvd) != null;

                    default:
                        return false;
                }
            }
            catch (Exception e)
            {
                Log.Error("Access.AjouterCommande : {Message}", e.Message);
                return false;
            }
        }

        public bool AjouterAbonnement(Abonnement abonnement)
        {
            try
            {
                string jsonCommande = JsonConvert.SerializeObject(new
                {
                    id = abonnement.Id,
                    dateCommande = abonnement.DateCommande,
                    montant = abonnement.Montant
                });
                var resCommande = TraitementRecup<Commande>(POST, "commande", "champs=" + jsonCommande);
                if (resCommande == null) return false;

                string jsonAbonnementRevue = JsonConvert.SerializeObject(new
                {
                    id = abonnement.Id,
                    dateFinAbonnement = abonnement.DateFinAbonnement,
                    idRevue = abonnement.IdRevue,
                });

                return TraitementRecup<Abonnement>(POST, "abonnement", "champs=" + jsonAbonnementRevue) != null;
            }
            catch (Exception e)
            {
                Log.Error("Access.AjouterAbonnement : {Message}", e.Message);
                return false;
            }
        }

        public bool ModifierSuiviCommande(string idCommande, string nouveauSuivi)
        {
            try
            {
                // Vérification des commandes
                var commandes = TraitementRecup<CommandeDocument>(GET, "commandedocument/" + convertToJson("id", idCommande), null);
                if (commandes.Count < 1) return false;
   
                string ancienSuivi = commandes[0].IdSuivi;

                if (!ChangementSuiviAutorise(ancienSuivi, nouveauSuivi)) return false;

                string jsonCommande = JsonConvert.SerializeObject(new
                {
                    idSuivi = nouveauSuivi
                });

                return TraitementRecup<CommandeDocument>(PUT, "commandedocument/" + idCommande, "champs=" + jsonCommande) != null;
            }
            catch (Exception e)
            {
                Log.Error("Access.ModifierSuiviCommande : {Message}", e.Message);
                return false;
            }
        }

        /// <summary>
        /// Vérifie qu'une commande peut passer d'une étape de suivi à une autre :
        /// - une commande livrée ou réglée ne revient pas à "en cours" ou "relancée"
        /// - une commande est réglée seulement si elle est déjà livrée
        /// </summary>
        /// <param name="ancienSuivi">id de l'étape actuelle</param>
        /// <param name="nouveauSuivi">id de l'étape demandée</param>
        /// <returns>true si le changement est autorisé</returns>
        public static bool ChangementSuiviAutorise(string ancienSuivi, string nouveauSuivi)
        {
            if (ancienSuivi == nouveauSuivi) return true;
            bool dejaLivree = ancienSuivi == SUIVI_LIVREE || ancienSuivi == SUIVI_REGLEE;
            if (dejaLivree && (nouveauSuivi == SUIVI_EN_COURS || nouveauSuivi == SUIVI_RELANCEE)) return false;
            if (nouveauSuivi == SUIVI_REGLEE && ancienSuivi != SUIVI_LIVREE) return false;
            return true;
        }

        public bool SupprimerCommande(CommandeDocument commande)
        {
            try
            {
                // Une commande livrée (ou réglée, donc déjà livrée) ne peut pas être supprimée
                if (commande.IdSuivi == SUIVI_LIVREE || commande.IdSuivi == SUIVI_REGLEE) return false;

                // Suppression du document
                return TraitementRecup<Commande>(DELETE, "commande/" + convertToJson("id", commande.Id), null) != null;
            }
            catch (Exception e)
            {
                Log.Error("Access.SupprimerCommande : {Message}", e.Message);
                return false;
            }
        }

        public bool SupprimerAbonnement(Abonnement commande)
        {
            try
            {
                // Suppression refusée si une parution a été reçue pendant l'abonnement
                var exemplaires = TraitementRecup<Exemplaire>(GET, "exemplaire/" + convertToJson("id", commande.IdRevue), null);
                for (int i = 0; i < exemplaires.Count; i++)
                {
                    if (ParutionDansAbonnement(commande.DateCommande, commande.DateFinAbonnement, exemplaires[i].DateAchat))
                    {
                        return false;
                    }
                }

                // Suppression de l'abonnement
                var res = TraitementRecup<Commande>(DELETE, "abonnement/" + convertToJson("id", commande.Id), null);
                if (res == null) return false;
                return TraitementRecup<Commande>(DELETE, "commande/" + convertToJson("id", commande.Id), null) != null;
            }
            catch (Exception e)
            {
                Log.Error("Access.SupprimerAbonnement : {Message}", e.Message);
                return false;
            }
        }

        /// <summary>
        /// Indique si une parution a été reçue pendant l'abonnement
        /// </summary>
        /// <param name="dateCommande">début de l'abonnement</param>
        /// <param name="dateFinAbonnement">fin de l'abonnement</param>
        /// <param name="dateAchat">date de la parution</param>
        /// <returns>true si la parution est entre les 2 dates</returns>
        public static bool ParutionDansAbonnement(DateTime dateCommande, DateTime dateFinAbonnement, DateTime dateAchat)
        {
            return dateAchat >= dateCommande && dateAchat <= dateFinAbonnement;
        }

        /// <summary>
        /// Traitement de la récupération du retour de l'api, avec conversion du json en liste pour les select (GET)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="methode">verbe HTTP (GET, POST, PUT, DELETE)</param>
        /// <param name="message">information envoyée dans l'url</param>
        /// <param name="parametres">paramètres à envoyer dans le body, au format "chp1=val1&chp2=val2&..."</param>
        /// <returns>liste d'objets récupérés (ou liste vide), null si un ajout, une modification ou une suppression a échoué</returns>
        private List<T> TraitementRecup<T> (String methode, String message, String parametres)
        {
            // trans
            List<T> liste = new List<T>();
            try
            {
                JObject retour = api.RecupDistant(methode, message, parametres);
                // extraction du code retourné
                String code = (String)retour["code"];
                if (code.Equals("200"))
                {
                    // dans le cas du GET (select), récupération de la liste d'objets
                    if (methode.Equals(GET))
                    {
                        String resultString = JsonConvert.SerializeObject(retour["result"]);
                        // construction de la liste d'objets à partir du retour de l'api
                        liste = JsonConvert.DeserializeObject<List<T>>(resultString, new CustomBooleanJsonConverter());
                    }
                }
                else
                {
                    Log.Warning("Access.TraitementRecup : code={Code} methode={Methode} message={Message} retour={Retour}", code, methode, message, (string)retour["message"]);
                    // un ajout, une modification ou une suppression refusé doit être signalé
                    if (!methode.Equals(GET))
                    {
                        return null;
                    }
                }
            }catch(Exception e)
            {
                Log.Fatal("Access.TraitementRecup : erreur d'accès à l'API. {Message}", e.Message);
                Environment.Exit(0);
            }
            return liste;
        }

        /// <summary>
        /// Convertit en json un couple nom/valeur
        /// </summary>
        /// <param name="nom"></param>
        /// <param name="valeur"></param>
        /// <returns>couple au format json</returns>
        private String convertToJson(Object nom, Object valeur)
        {
            Dictionary<Object, Object> dictionary = new Dictionary<Object, Object>();
            dictionary.Add(nom, valeur);
            return JsonConvert.SerializeObject(dictionary);
        }

        /// <summary>
        /// Modification du convertisseur Json pour gérer le format de date
        /// </summary>
        private sealed class CustomDateTimeConverter : IsoDateTimeConverter
        {
            public CustomDateTimeConverter()
            {
                base.DateTimeFormat = "yyyy-MM-dd";
            }
        }

        /// <summary>
        /// Modification du convertisseur Json pour prendre en compte les booléens
        /// classe trouvée sur le site :
        /// https://www.thecodebuzz.com/newtonsoft-jsonreaderexception-could-not-convert-string-to-boolean/
        /// </summary>
        private sealed class CustomBooleanJsonConverter : JsonConverter<bool>
        {
            public override bool ReadJson(JsonReader reader, Type objectType, bool existingValue, bool hasExistingValue, JsonSerializer serializer)
            {
                return Convert.ToBoolean(reader.ValueType == typeof(string) ? Convert.ToByte(reader.Value) : reader.Value);
            }

            public override void WriteJson(JsonWriter writer, bool value, JsonSerializer serializer)
            {
                serializer.Serialize(writer, value);
            }
        }
    }
}
