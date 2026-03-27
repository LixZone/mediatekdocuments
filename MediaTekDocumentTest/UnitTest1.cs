using MediaTekDocuments.model;

namespace MediaTekDocumentTest
{
    /// <summary>
    /// Tests unitaires sur les classes du package Model.
    /// Chaque méthode de test vérifie le bon fonctionnement
    /// d'une classe ou d'un comportement spécifique.
    /// </summary>
    [TestClass]
    public class ModelTests
    {

        /// <summary>
        /// Vérifie que le constructeur de Categorie initialise correctement Id et Libelle.
        /// </summary>
        [TestMethod]
        public void TestCategorie_Constructeur()
        {
            Categorie cat = new Genre("10001", "Roman");
            Assert.AreEqual("10001", cat.Id);
            Assert.AreEqual("Roman", cat.Libelle);
        }

        /// <summary>
        /// Vérifie que ToString() retourne le libellé (utilisé par les ComboBox).
        /// </summary>
        [TestMethod]
        public void TestCategorie_ToString_RetourneLibelle()
        {
            Categorie cat = new Genre("10001", "Roman");
            Assert.AreEqual("Roman", cat.ToString());
        }


        /// <summary>Vérifie la création d'un Genre (hérite de Categorie).</summary>
        [TestMethod]
        public void TestGenre_Constructeur()
        {
            Genre genre = new Genre("10002", "Policier");
            Assert.AreEqual("10002", genre.Id);
            Assert.AreEqual("Policier", genre.Libelle);
        }

        /// <summary>Vérifie la création d'un Rayon.</summary>
        [TestMethod]
        public void TestRayon_Constructeur()
        {
            Rayon rayon = new Rayon("LV001", "Littérature étrangère");
            Assert.AreEqual("LV001", rayon.Id);
            Assert.AreEqual("Littérature étrangère", rayon.Libelle);
        }

        /// <summary>Vérifie la création d'un Public.</summary>
        [TestMethod]
        public void TestPublic_Constructeur()
        {
            Public pub = new Public("00002", "Adultes");
            Assert.AreEqual("00002", pub.Id);
            Assert.AreEqual("Adultes", pub.Libelle);
        }

        /// <summary>Vérifie la création d'un Suivi.</summary>
        [TestMethod]
        public void TestSuivi_Constructeur()
        {
            Suivi suivi = new Suivi("1", "en cours");
            Assert.AreEqual("1", suivi.Id);
            Assert.AreEqual("en cours", suivi.Libelle);
        }

        /// <summary>Vérifie la création d'un Etat.</summary>
        [TestMethod]
        public void TestEtat_Constructeur()
        {
            Etat etat = new Etat("00001", "neuf");
            Assert.AreEqual("00001", etat.Id);
            Assert.AreEqual("neuf", etat.Libelle);
        }


        /// <summary>Vérifie que Document stocke correctement toutes ses propriétés.</summary>
        [TestMethod]
        public void TestDocument_Constructeur_ToutesLesProprietes()
        {
            // On teste via Livre qui hérite de Document
            Livre livre = new Livre(
                "00001", "Quand sort la recluse", "img.jpg",
                "1234567890123", "Fred Vargas", "Commissaire Adamsberg",
                "10014", "Policier", "00002", "Adultes", "LV003", "Policiers français étrangers");

            Assert.AreEqual("00001", livre.Id);
            Assert.AreEqual("Quand sort la recluse", livre.Titre);
            Assert.AreEqual("img.jpg", livre.Image);
            Assert.AreEqual("10014", livre.IdGenre);
            Assert.AreEqual("Policier", livre.Genre);
            Assert.AreEqual("00002", livre.IdPublic);
            Assert.AreEqual("Adultes", livre.Public);
            Assert.AreEqual("LV003", livre.IdRayon);
            Assert.AreEqual("Policiers français étrangers", livre.Rayon);
        }


        /// <summary>Vérifie les propriétés spécifiques à Livre.</summary>
        [TestMethod]
        public void TestLivre_ProprieteSpecifiques()
        {
            Livre livre = new Livre(
                "00001", "Titre", "", "9782070360024", "Fred Vargas", "Commissaire Adamsberg",
                "10014", "Policier", "00002", "Adultes", "LV003", "Policiers");

            Assert.AreEqual("9782070360024", livre.Isbn);
            Assert.AreEqual("Fred Vargas", livre.Auteur);
            Assert.AreEqual("Commissaire Adamsberg", livre.Collection);
        }

        /// <summary>Vérifie qu'un Livre avec des champs vides ne lève pas d'exception.</summary>
        [TestMethod]
        public void TestLivre_ChampsVides_PasException()
        {
            Livre livre = new Livre("00002", "Titre", "", "", "", "", "10001", "Genre", "00001", "Public", "LV001", "Rayon");
            Assert.AreEqual("", livre.Isbn);
            Assert.AreEqual("", livre.Auteur);
        }


        /// <summary>Vérifie les propriétés spécifiques à Dvd.</summary>
        [TestMethod]
        public void TestDvd_ProprieteSpecifiques()
        {
            Dvd dvd = new Dvd(
                "20001", "Star Wars 5", "", 124, "George Lucas",
                "Luc est entraîné par Yoda…",
                "10002", "Science Fiction", "00003", "Tous publics", "DF001", "DVD films");

            Assert.AreEqual(124, dvd.Duree);
            Assert.AreEqual("George Lucas", dvd.Realisateur);
            Assert.AreEqual("Luc est entraîné par Yoda…", dvd.Synopsis);
        }


        /// <summary>Vérifie les propriétés spécifiques à Revue.</summary>
        [TestMethod]
        public void TestRevue_ProprieteSpecifiques()
        {
            Revue revue = new Revue(
                "10001", "Arts Magazine", "", "10016", "Presse Culturelle",
                "00002", "Adultes", "PR002", "Magazines", "MS", 52);

            Assert.AreEqual("MS", revue.Periodicite);
            Assert.AreEqual(52, revue.DelaiMiseADispo);
        }


        /// <summary>Vérifie la création d'un Exemplaire avec toutes ses propriétés.</summary>
        [TestMethod]
        public void TestExemplaire_Constructeur()
        {
            DateTime date = new DateTime(2021, 12, 1);
            Exemplaire ex = new Exemplaire(418, date, "", "00001", "neuf", "10002");

            Assert.AreEqual(418, ex.Numero);
            Assert.AreEqual(date, ex.DateAchat);
            Assert.AreEqual("", ex.Photo);
            Assert.AreEqual("00001", ex.IdEtat);
            Assert.AreEqual("neuf", ex.Etat);
            Assert.AreEqual("10002", ex.Id);
        }

        /// <summary>Vérifie que l'état d'un exemplaire est modifiable.</summary>
        [TestMethod]
        public void TestExemplaire_ModificationEtat()
        {
            Exemplaire ex = new Exemplaire(1, DateTime.Now, "", "00001", "neuf", "00001");
            ex.IdEtat = "00002";
            ex.Etat = "usagé";

            Assert.AreEqual("00002", ex.IdEtat);
            Assert.AreEqual("usagé", ex.Etat);
        }

        /// <summary>Vérifie la création d'une Commande de base.</summary>
        [TestMethod]
        public void TestCommande_Constructeur()
        {
            DateTime date = new DateTime(2023, 5, 10);
            Commande cmd = new Commande("CMD01", date, 49.99);

            Assert.AreEqual("CMD01", cmd.Id);
            Assert.AreEqual(date, cmd.DateCommande);
            Assert.AreEqual(49.99, cmd.Montant, 0.001);
        }

        /// <summary>Vérifie la création d'une CommandeDocument avec toutes ses propriétés.</summary>
        [TestMethod]
        public void TestCommandeDocument_Constructeur()
        {
            DateTime date = new DateTime(2023, 3, 15);
            CommandeDocument cd = new CommandeDocument(
                "CMD01", "00001", "1", "en cours", 3, date, 75.0);

            Assert.AreEqual("CMD01", cd.Id);
            Assert.AreEqual("00001", cd.IdLivreDvd);
            Assert.AreEqual("1", cd.IdSuivi);
            Assert.AreEqual("en cours", cd.Suivi);
            Assert.AreEqual(3, cd.NbExemplaire);
            Assert.AreEqual(date, cd.DateCommande);
            Assert.AreEqual(75.0, cd.Montant, 0.001);
        }


        /// <summary>Vérifie la création d'un Abonnement avec toutes ses propriétés.</summary>
        [TestMethod]
        public void TestAbonnement_Constructeur()
        {
            DateTime dateCommande = new DateTime(2023, 1, 1);
            DateTime dateFin = new DateTime(2023, 12, 31);
            Abonnement abo = new Abonnement("ABO01", "10001", dateFin, dateCommande, 120.0);

            Assert.AreEqual("ABO01", abo.Id);
            Assert.AreEqual("10001", abo.IdRevue);
            Assert.AreEqual(dateFin, abo.DateFinAbonnement);
            Assert.AreEqual(dateCommande, abo.DateCommande);
            Assert.AreEqual(120.0, abo.Montant, 0.001);
        }

        /// <summary>Vérifie que la date de fin est postérieure à la date de commande.</summary>
        [TestMethod]
        public void TestAbonnement_DateFinPosterieure()
        {
            DateTime dateCommande = new DateTime(2023, 1, 1);
            DateTime dateFin = new DateTime(2023, 12, 31);
            Abonnement abo = new Abonnement("ABO01", "10001", dateFin, dateCommande, 120.0);

            Assert.IsTrue(abo.DateFinAbonnement > abo.DateCommande);
        }


        /// <summary>Vérifie la création d'un Utilisateur.</summary>
        [TestMethod]
        public void TestUtilisateur_Constructeur()
        {
            Utilisateur u = new Utilisateur(1, "dupont", "dupont123", "SRV01", "Administratif");

            Assert.AreEqual("dupont", u.Login);
            Assert.AreEqual("dupont123", u.Password);
            Assert.AreEqual("SRV01", u.IdService);
            Assert.AreEqual("Administratif", u.Service);
        }


        /// <summary>Vérifie la création d'un Service.</summary>
        [TestMethod]
        public void TestService_Constructeur()
        {
            Service srv = new Service("SRV01", "Administratif");

            Assert.AreEqual("SRV01", srv.Id);
            Assert.AreEqual("Administratif", srv.Nom);
        }
    }
}