using System;
using System.Windows.Forms;
using MediaTekDocuments.model;
using MediaTekDocuments.controller;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.IO;

namespace MediaTekDocuments.view

{
    /// <summary>
    /// Classe d'affichage
    /// </summary>
    public partial class FrmMediatek : Form
    {
        #region Commun
        private readonly FrmMediatekController controller;
        private readonly BindingSource bdgGenres = new BindingSource();
        private readonly BindingSource bdgPublics = new BindingSource();
        private readonly BindingSource bdgRayons = new BindingSource();
        private readonly BindingSource bdgGenresEdit = new BindingSource();
        private readonly BindingSource bdgPublicsEdit = new BindingSource();
        private readonly BindingSource bdgRayonsEdit = new BindingSource();
        private readonly BindingSource bdgEtatsLivre = new BindingSource();
        private readonly BindingSource bdgEtatsDvd = new BindingSource();
        private readonly BindingSource bdgEtatsRevue = new BindingSource();

        private bool modeAjoutLivre = false;
        private bool modeAjoutExemplaireLivre = false;
        private bool modeAjoutDvd = false;
        private bool modeExemplaireDvd = false;
        private bool modeAjoutRevue = false;

        /// <summary>
        /// Constructeur : création du contrôleur lié à ce formulaire
        /// </summary>
        internal FrmMediatek(Utilisateur utilisateur)
        {
            InitializeComponent();
            this.controller = new FrmMediatekController();

            AppliquerDroitsAcces(utilisateur);

            List<Abonnement> alertes = controller.GetAbonnementsFinProche();

            if (alertes.Count > 0)
            {
                string message = "Abonnements à renouveler :\n\n";

                foreach (Abonnement abo in alertes)
                {
                    message += abo.IdRevue + " - fin le " + abo.DateFinAbonnement.ToString("dd/MM/yyyy") + "\n";
                }

                MessageBox.Show(message, "Alerte abonnements");
            }
            
        }

        /// <summary>
        /// Applique les restrictions d'interface selon le service de l'utilisateur.
        /// </summary>
        private void AppliquerDroitsAcces(Utilisateur utilisateur)
        {
            bool lectureSeule = utilisateur.Service.Equals("Prêts", StringComparison.OrdinalIgnoreCase);

            if (lectureSeule)
            {
                btnAjoutLivre.Visible = false;
                btnModifierLivre.Visible = false;
                btnSupprimerLivre.Visible = false;
                btnCommandesLivre.Visible = false;
                btnModifierExemplaire.Visible = false;
                btnSupprimerExemplaire.Visible = false;

                btnAjoutDvd.Visible = false;
                btnModifierDvd.Visible = false;
                btnSupprimerDvd.Visible = false;
                btnCommandesDvd.Visible = false;
                btnModifierExemplaireDvd.Visible = false;
                btnSupprimerExemplaireDvd.Visible = false;

                btnAjoutRevue.Visible = false;
                btnModifierRevue.Visible = false;
                btnSupprimerRevue.Visible = false;
                btnCommandesRevue.Visible = false;
                tabReceptionRevue.Enabled = false;
            }
            // Administratif et Admin : rien à masquer (accès complet)
        }

        /// <summary>
        /// Rempli un des 3 combo (genre, public, rayon)
        /// </summary>
        /// <param name="lesCategories">liste des objets de type Genre ou Public ou Rayon</param>
        /// <param name="bdg">bindingsource contenant les informations</param>
        /// <param name="cbx">combobox à remplir</param>
        public void RemplirComboCategorie(List<Categorie> lesCategories, BindingSource bdg, ComboBox cbx)
        {
            bdg.DataSource = lesCategories;
            cbx.DataSource = bdg;
            cbx.DisplayMember = "Libelle";
            cbx.ValueMember = "Id";
        }
        #endregion

        #region Onglet Livres
        private readonly BindingSource bdgLivresListe = new BindingSource();
        private List<Livre> lesLivres = new List<Livre>();
        private List<Exemplaire> lesExemplairesLivre = new List<Exemplaire>();
        private readonly BindingSource bdgExemplairesLivreListe = new BindingSource();

        /// <summary>
        /// Ouverture de l'onglet Livres : 
        /// appel des méthodes pour remplir le datagrid des livres et des combos (genre, rayon, public)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TabLivres_Enter(object sender, EventArgs e)
        {
            ActiverModificationLivre(false, null);

            lesLivres = controller.GetAllLivres();
            RemplirComboCategorie(controller.GetAllGenres(), bdgGenres, cbxLivresGenres);
            RemplirComboCategorie(controller.GetAllPublics(), bdgPublics, cbxLivresPublics);
            RemplirComboCategorie(controller.GetAllRayons(), bdgRayons, cbxLivresRayons);
            RemplirComboCategorie(controller.GetAllGenres(), bdgGenresEdit, cbxLivreGenreEdit);
            RemplirComboCategorie(controller.GetAllPublics(), bdgPublicsEdit, cbxLivrePublicEdit);
            RemplirComboCategorie(controller.GetAllRayons(), bdgRayonsEdit, cbxLivreRayonEdit);
            RemplirComboCategorie(controller.GetAllEtats(), bdgEtatsLivre, cbxExemplaireEtatEdit);
            RemplirLivresListeComplete();
        }

        /// <summary>
        /// Remplit le dategrid avec la liste reçue en paramètre
        /// </summary>
        /// <param name="livres">liste de livres</param>
        private void RemplirLivresListe(List<Livre> livres)
        {
            bdgLivresListe.DataSource = livres;
            dgvLivresListe.DataSource = bdgLivresListe;
            dgvLivresListe.Columns["isbn"].Visible = false;
            dgvLivresListe.Columns["idRayon"].Visible = false;
            dgvLivresListe.Columns["idGenre"].Visible = false;
            dgvLivresListe.Columns["idPublic"].Visible = false;
            dgvLivresListe.Columns["image"].Visible = false;
            dgvLivresListe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvLivresListe.Columns["id"].DisplayIndex = 0;
            dgvLivresListe.Columns["titre"].DisplayIndex = 1;
        }

        /// <summary>
        /// Recherche et affichage du livre dont on a saisi le numéro.
        /// Si non trouvé, affichage d'un MessageBox.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLivresNumRecherche_Click(object sender, EventArgs e)
        {
            if (!txbLivresNumRecherche.Text.Equals(""))
            {
                txbLivresTitreRecherche.Text = "";
                cbxLivresGenres.SelectedIndex = -1;
                cbxLivresRayons.SelectedIndex = -1;
                cbxLivresPublics.SelectedIndex = -1;
                Livre livre = lesLivres.Find(x => x.Id.Equals(txbLivresNumRecherche.Text));
                if (livre != null)
                {
                    List<Livre> livres = new List<Livre>() { livre };
                    RemplirLivresListe(livres);
                }
                else
                {
                    MessageBox.Show("numéro introuvable");
                    RemplirLivresListeComplete();
                }
            }
            else
            {
                RemplirLivresListeComplete();
            }
        }

        /// <summary>
        /// Recherche et affichage des livres dont le titre matche acec la saisie.
        /// Cette procédure est exécutée à chaque ajout ou suppression de caractère
        /// dans le textBox de saisie.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TxbLivresTitreRecherche_TextChanged(object sender, EventArgs e)
        {
            if (!txbLivresTitreRecherche.Text.Equals(""))
            {
                cbxLivresGenres.SelectedIndex = -1;
                cbxLivresRayons.SelectedIndex = -1;
                cbxLivresPublics.SelectedIndex = -1;
                txbLivresNumRecherche.Text = "";
                List<Livre> lesLivresParTitre;
                lesLivresParTitre = lesLivres.FindAll(x => x.Titre.ToLower().Contains(txbLivresTitreRecherche.Text.ToLower()));
                RemplirLivresListe(lesLivresParTitre);
            }
            else
            {
                // si la zone de saisie est vide et aucun élément combo sélectionné, réaffichage de la liste complète
                if (cbxLivresGenres.SelectedIndex < 0 && cbxLivresPublics.SelectedIndex < 0 && cbxLivresRayons.SelectedIndex < 0
                    && txbLivresNumRecherche.Text.Equals(""))
                {
                    RemplirLivresListeComplete();
                }
            }
        }

        /// <summary>
        /// Affichage des informations du livre sélectionné
        /// </summary>
        /// <param name="livre">le livre</param>
        private void AfficheLivresInfos(Livre livre)
        {
            txbLivresAuteur.Text = livre.Auteur;
            txbLivresCollection.Text = livre.Collection;
            txbLivresImage.Text = livre.Image;
            txbLivresIsbn.Text = livre.Isbn;
            txbLivresNumero.Text = livre.Id;
            txbLivresGenre.Text = livre.Genre;
            txbLivresPublic.Text = livre.Public;
            txbLivresRayon.Text = livre.Rayon;
            txbLivresTitre.Text = livre.Titre;
            string image = livre.Image;
            try
            {
                pcbLivresImage.Image = Image.FromFile(image);
            }
            catch
            {
                pcbLivresImage.Image = null;
            }
        }


        /// <summary>
        /// Activer les modifications du livre sélectionné
        /// </summary>
        /// <param name="modifEnCours">modification en cours</param>
        private void ActiverModificationLivre(bool modifEnCours, Livre livre)
        {
            txbLivresAuteur.ReadOnly = !modifEnCours;
            txbLivresCollection.ReadOnly = !modifEnCours;
            txbLivresImage.ReadOnly = !modifEnCours;
            txbLivresIsbn.ReadOnly = !modifEnCours;
            txbLivresNumero.Enabled = false;
            txbLivresGenre.ReadOnly = !modifEnCours;
            txbLivresPublic.ReadOnly = !modifEnCours;
            txbLivresRayon.ReadOnly = !modifEnCours;
            txbLivresTitre.ReadOnly = !modifEnCours;
            btnEnregistrerLivre.Visible = modifEnCours;
            btnAnnulerLivre.Visible = modifEnCours;
            cbxLivreGenreEdit.Visible = modifEnCours;
            cbxLivrePublicEdit.Visible = modifEnCours;
            cbxLivreRayonEdit.Visible = modifEnCours;
            txbLivresPublic.Visible = !modifEnCours;
            txbLivresGenre.Visible = !modifEnCours;
            txbLivresRayon.Visible = !modifEnCours;
            if(livre != null)
            {
                cbxLivreGenreEdit.SelectedValue = livre.IdGenre;
                cbxLivrePublicEdit.SelectedValue = livre.IdPublic;
                cbxLivreRayonEdit.SelectedValue = livre.IdRayon;

            }
            else
            {
                cbxLivreGenreEdit.SelectedValue = "";
                cbxLivrePublicEdit.SelectedValue = "";
                cbxLivreRayonEdit.SelectedValue = "";
            }
        }

        /// <summary>
        /// Vide les zones d'affichage des informations du livre
        /// </summary>
        private void VideLivresInfos()
        {
            txbLivresAuteur.Text = "";
            txbLivresCollection.Text = "";
            txbLivresImage.Text = "";
            txbLivresIsbn.Text = "";
            txbLivresNumero.Text = "";
            txbLivresGenre.Text = "";
            txbLivresPublic.Text = "";
            txbLivresRayon.Text = "";
            txbLivresTitre.Text = "";
            pcbLivresImage.Image = null;
        }

        /// <summary>
        /// Filtre sur le genre
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CbxLivresGenres_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxLivresGenres.SelectedIndex >= 0)
            {
                txbLivresTitreRecherche.Text = "";
                txbLivresNumRecherche.Text = "";
                Genre genre = (Genre)cbxLivresGenres.SelectedItem;
                List<Livre> livres = lesLivres.FindAll(x => x.Genre.Equals(genre.Libelle));
                RemplirLivresListe(livres);
                cbxLivresRayons.SelectedIndex = -1;
                cbxLivresPublics.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Filtre sur la catégorie de public
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CbxLivresPublics_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxLivresPublics.SelectedIndex >= 0)
            {
                txbLivresTitreRecherche.Text = "";
                txbLivresNumRecherche.Text = "";
                Public lePublic = (Public)cbxLivresPublics.SelectedItem;
                List<Livre> livres = lesLivres.FindAll(x => x.Public.Equals(lePublic.Libelle));
                RemplirLivresListe(livres);
                cbxLivresRayons.SelectedIndex = -1;
                cbxLivresGenres.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Filtre sur le rayon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CbxLivresRayons_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxLivresRayons.SelectedIndex >= 0)
            {
                txbLivresTitreRecherche.Text = "";
                txbLivresNumRecherche.Text = "";
                Rayon rayon = (Rayon)cbxLivresRayons.SelectedItem;
                List<Livre> livres = lesLivres.FindAll(x => x.Rayon.Equals(rayon.Libelle));
                RemplirLivresListe(livres);
                cbxLivresGenres.SelectedIndex = -1;
                cbxLivresPublics.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Sur la sélection d'une ligne ou cellule dans le grid
        /// affichage des informations du livre
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DgvLivresListe_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLivresListe.CurrentCell != null)
            {
                try
                {
                    this.grpLivresInfos.Text = "Informations détaillées";
                    ActiverModificationLivre(false, null);
                    Livre livre = (Livre)bdgLivresListe.List[bdgLivresListe.Position];
                    AfficheLivresInfos(livre);
                    lesExemplairesLivre = controller.GetExemplairesRevue(livre.Id);
                    RemplirExemplaireLivreListeComplete();
                }
                catch
                {
                    VideLivresZones();
                }
            }
            else
            {
                VideLivresInfos();
            }
        }

        /// <summary>
        /// Affichage de la liste complète des commandes
        /// et annulation de toutes les recherches et filtres
        /// </summary>
        private void RemplirExemplaireLivreListeComplete()
        {
            RemplirExemplaireLivreListe(lesExemplairesLivre);
        }


        /// <summary>
        /// Remplit le dategrid avec la liste reçue en paramètre
        /// </summary>
        /// <param name="commandes">liste de commandes</param>
        private void RemplirExemplaireLivreListe(List<Exemplaire> exemplaires)
        {
            bdgExemplairesLivreListe.DataSource = exemplaires;
            dgvExemplaireLivre.DataSource = bdgExemplairesLivreListe;
            dgvExemplaireLivre.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvExemplaireLivre.Columns["numero"].DisplayIndex = 0;
            dgvExemplaireLivre.Columns["idEtat"].Visible = false;
            dgvExemplaireLivre.Columns["id"].Visible = false;
            dgvExemplaireLivre.Columns["photo"].Visible = false;
            dgvExemplaireLivre.Columns["dateAchat"].DisplayIndex = 1;
        }

        /// <summary>
        /// Vide les zones d'affichage des informations du livre
        /// </summary>
        private void VideExemplaireInfos()
        {
            txbExemplaireId.Text = "";
            txbExemplaireDateAchat.Text = "";
            txbNumeroExemplaire.Text = "";
            txbExemplaireEtat.Text = "";
            txbPhotoExemplaires.Text = "";
        }

        
        /// <summary>
        /// Activer les modifications de la commande sélectionnée
        /// </summary>
        /// <param name="modifEnCours">modification en cours</param>
        private void ActiverModificationExemplaire(bool modifEnCours, Exemplaire exemplaire)
        {
            txbExemplaireId.Enabled = false;
            txbExemplaireEtat.ReadOnly = !modifEnCours;
            btnEnregistrerExemplaire.Visible = modifEnCours;
            btnAnnulerExemplaire.Visible = modifEnCours;
            cbxExemplaireEtatEdit.Visible = modifEnCours;
            txbExemplaireEtat.Visible = !modifEnCours;
            if (exemplaire != null)
            {
                cbxExemplaireEtatEdit.SelectedValue = exemplaire.IdEtat;
            }
        }

        private void AfficheExemplaireInfos(Exemplaire exemplaire)
        {
            txbExemplaireId.Text = exemplaire.Id;
            txbExemplaireDateAchat.Text = exemplaire.DateAchat.ToString("dd/MM/yyyy");
            txbNumeroExemplaire.Text = exemplaire.Numero.ToString();
            txbPhotoExemplaires.Text = exemplaire.Photo.ToString();
            txbExemplaireEtat.Text = exemplaire.Etat;
        }

        private void DgvExemplaireLivreListe_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvExemplaireLivre.CurrentCell != null)
            {
                try
                {
                    this.grpExemplaireInfos.Text = "Informations détaillées";
                    ActiverModificationExemplaire(false, null);
                    Exemplaire exemplaire = (Exemplaire)bdgExemplairesLivreListe.List[bdgExemplairesLivreListe.Position];
                    AfficheExemplaireInfos(exemplaire);
                }
                catch
                {
                    VideExemplaireInfos();
                }
            }
        }

        private void DgvExemplaireLivreListe_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string col = dgvExemplaireLivre.Columns[e.ColumnIndex].HeaderText;

            List<Exemplaire> sorted = new List<Exemplaire>();

            switch (col)
            {
                case "Numero":
                    sorted = lesExemplairesLivre.OrderBy(o => o.Numero).ToList();
                    break;
                case "DateAchat":
                    sorted = lesExemplairesLivre.OrderBy(o => o.DateAchat).Reverse().ToList();
                    break;
                case "Etat":
                    sorted = lesExemplairesLivre.OrderBy(o => o.IdEtat).ToList();
                    break;
                case "Photo":
                    sorted = lesExemplairesLivre.OrderBy(o => o.Photo).ToList();
                    break;
            }

            RemplirExemplaireLivreListe(sorted);
        }

        private void btnEnregistrerExemplaireLivre_Click(object sender, EventArgs e)
        {
            string idDocument = txbExemplaireId.Text;
            int numero = int.Parse(txbNumeroExemplaire.Text);
            string idEtat = cbxExemplaireEtatEdit.SelectedValue.ToString();
            string photo = txbPhotoExemplaires.Text;
            DateTime dateAchat = DateTime.Parse(txbExemplaireDateAchat.Text);

            Exemplaire exemplaire = new Exemplaire(
                numero,
                dateAchat,
                photo,
                idEtat,
                "",
                idDocument
            );

            bool ok = controller.ModifierEtatExemplaire(exemplaire);

            if (ok)
            {
                if (bdgLivresListe.Current != null)
                {
                    Livre livre = (Livre)bdgLivresListe.List[bdgLivresListe.Position];
                    lesExemplairesLivre = controller.GetExemplairesRevue(livre.Id);
                    lesExemplairesLivre = lesExemplairesLivre.OrderByDescending(ex => ex.DateAchat).ToList();
                    RemplirExemplaireLivreListe(lesExemplairesLivre);
                }
                ActiverModificationExemplaire(false, null);
                MessageBox.Show("État mis à jour avec succès.", titreFenetreInformation);
            }
            else
            {
                MessageBox.Show("Erreur lors de la mise à jour de l'état.", titreFenetreInformation);
            }
        }

        private void btnAnnulerExemplaireLivre_Click(object sender, EventArgs e)
        {
            ActiverModificationExemplaire(false, null);
            this.grpExemplaireInfos.Text = "Informations détaillées";
        }

        private void btnModifierExemplaireLivre_Click(object sender, EventArgs e)
        {
            if (dgvExemplaireLivre.SelectedRows.Count > 0)
            {
                modeAjoutExemplaireLivre = false;
                this.grpExemplaireInfos.Text = "Modifier le statut de l'exemplaire";
                Exemplaire exemplaire = (Exemplaire)bdgExemplairesLivreListe.List[bdgExemplairesLivreListe.Position];
                AfficheExemplaireInfos(exemplaire);
                ActiverModificationExemplaire(true, exemplaire);
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.");
            }
        }

        private void btnSupprimerExemplaireLivre_Click(object sender, EventArgs e)
        {
            if (dgvExemplaireLivre.SelectedRows.Count > 0)
            {
                Exemplaire exemplaire = (Exemplaire)bdgExemplairesLivreListe.List[bdgExemplairesLivreListe.Position];
                if (MessageBox.Show("Voulez-vous vraiment supprimer l'exemplaire n°" + exemplaire.Numero + " ?",
                    "Confirmation de suppression", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = controller.SupprimerExemplaire(exemplaire.Id, exemplaire.Numero);
                    if (ok)
                    {
                        Livre livre = (Livre)bdgLivresListe.List[bdgLivresListe.Position];
                        lesExemplairesLivre = controller.GetExemplairesRevue(livre.Id);
                        lesExemplairesLivre = lesExemplairesLivre.OrderByDescending(ex => ex.DateAchat).ToList();
                        RemplirExemplaireLivreListe(lesExemplairesLivre);
                        VideExemplaireInfos();
                        MessageBox.Show("Exemplaire supprimé.", titreFenetreInformation);
                    }
                    else
                    {
                        MessageBox.Show("Impossible de supprimer l'exemplaire.", titreFenetreInformation);
                    }
                }
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }
        }

        /// <summary>
        /// Sur le clic du bouton d'annulation, affichage de la liste complète des livres
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLivresAnnulPublics_Click(object sender, EventArgs e)
        {
            RemplirLivresListeComplete();
        }

        /// <summary>
        /// Sur le clic du bouton d'annulation, affichage de la liste complète des livres
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLivresAnnulRayons_Click(object sender, EventArgs e)
        {
            RemplirLivresListeComplete();
        }

        /// <summary>
        /// Sur le clic du bouton d'annulation, affichage de la liste complète des livres
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnLivresAnnulGenres_Click(object sender, EventArgs e)
        {
            RemplirLivresListeComplete();
        }

        /// <summary>
        /// Affichage de la liste complète des livres
        /// et annulation de toutes les recherches et filtres
        /// </summary>
        private void RemplirLivresListeComplete()
        {
            RemplirLivresListe(lesLivres);
            VideLivresZones();
        }

        /// <summary>
        /// vide les zones de recherche et de filtre
        /// </summary>
        private void VideLivresZones()
        {
            cbxLivresGenres.SelectedIndex = -1;
            cbxLivresRayons.SelectedIndex = -1;
            cbxLivresPublics.SelectedIndex = -1;
            txbLivresNumRecherche.Text = "";
            txbLivresTitreRecherche.Text = "";
        }

        /// <summary>
        /// Tri sur les colonnes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DgvLivresListe_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            VideLivresZones();
            string titreColonne = dgvLivresListe.Columns[e.ColumnIndex].HeaderText;
            List<Livre> sortedList = new List<Livre>();
            switch (titreColonne)
            {
                case "Id":
                    sortedList = lesLivres.OrderBy(o => o.Id).ToList();
                    break;
                case "Titre":
                    sortedList = lesLivres.OrderBy(o => o.Titre).ToList();
                    break;
                case "Collection":
                    sortedList = lesLivres.OrderBy(o => o.Collection).ToList();
                    break;
                case "Auteur":
                    sortedList = lesLivres.OrderBy(o => o.Auteur).ToList();
                    break;
                case "Genre":
                    sortedList = lesLivres.OrderBy(o => o.Genre).ToList();
                    break;
                case "Public":
                    sortedList = lesLivres.OrderBy(o => o.Public).ToList();
                    break;
                case "Rayon":
                    sortedList = lesLivres.OrderBy(o => o.Rayon).ToList();
                    break;
            }
            RemplirLivresListe(sortedList);
        }
        #endregion

        #region Onglet Dvd
        private readonly BindingSource bdgDvdListe = new BindingSource();
        private List<Dvd> lesDvd = new List<Dvd>();
        private List<Exemplaire> lesExemplairesDvd = new List<Exemplaire>();
        private readonly BindingSource bdgExemplairesDvdListe = new BindingSource();

        /// <summary>
        /// Ouverture de l'onglet Dvds : 
        /// appel des méthodes pour remplir le datagrid des dvd et des combos (genre, rayon, public)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabDvd_Enter(object sender, EventArgs e)
        {
            ActiverModificationDvd(false, null);
            lesDvd = controller.GetAllDvd();
            RemplirComboCategorie(controller.GetAllGenres(), bdgGenres, cbxDvdGenres);
            RemplirComboCategorie(controller.GetAllPublics(), bdgPublics, cbxDvdPublics);
            RemplirComboCategorie(controller.GetAllRayons(), bdgRayons, cbxDvdRayons);
            RemplirComboCategorie(controller.GetAllGenres(), bdgGenresEdit, cbxDvdGenreEdit);
            RemplirComboCategorie(controller.GetAllPublics(), bdgPublicsEdit, cbxDvdPublicEdit);
            RemplirComboCategorie(controller.GetAllRayons(), bdgRayonsEdit, cbxDvdRayonEdit);
            RemplirComboCategorie(controller.GetAllEtats(), bdgEtatsDvd, cbxExemplaireEtatDvdEdit);
            RemplirDvdListeComplete();
        }

        /// <summary>
        /// Remplit le dategrid avec la liste reçue en paramètre
        /// </summary>
        /// <param name="Dvds">liste de dvd</param>
        private void RemplirDvdListe(List<Dvd> Dvds)
        {
            bdgDvdListe.DataSource = Dvds;
            dgvDvdListe.DataSource = bdgDvdListe;
            dgvDvdListe.Columns["idRayon"].Visible = false;
            dgvDvdListe.Columns["idGenre"].Visible = false;
            dgvDvdListe.Columns["idPublic"].Visible = false;
            dgvDvdListe.Columns["image"].Visible = false;
            dgvDvdListe.Columns["synopsis"].Visible = false;
            dgvDvdListe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvDvdListe.Columns["id"].DisplayIndex = 0;
            dgvDvdListe.Columns["titre"].DisplayIndex = 1;
        }

        /// <summary>
        /// Recherche et affichage du Dvd dont on a saisi le numéro.
        /// Si non trouvé, affichage d'un MessageBox.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDvdNumRecherche_Click(object sender, EventArgs e)
        {
            if (!txbDvdNumRecherche.Text.Equals(""))
            {
                txbDvdTitreRecherche.Text = "";
                cbxDvdGenres.SelectedIndex = -1;
                cbxDvdRayons.SelectedIndex = -1;
                cbxDvdPublics.SelectedIndex = -1;
                Dvd dvd = lesDvd.Find(x => x.Id.Equals(txbDvdNumRecherche.Text));
                if (dvd != null)
                {
                    List<Dvd> Dvd = new List<Dvd>() { dvd };
                    RemplirDvdListe(Dvd);
                }
                else
                {
                    MessageBox.Show("numéro introuvable");
                    RemplirDvdListeComplete();
                }
            }
            else
            {
                RemplirDvdListeComplete();
            }
        }

        /// <summary>
        /// Recherche et affichage des Dvd dont le titre matche acec la saisie.
        /// Cette procédure est exécutée à chaque ajout ou suppression de caractère
        /// dans le textBox de saisie.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txbDvdTitreRecherche_TextChanged(object sender, EventArgs e)
        {
            if (!txbDvdTitreRecherche.Text.Equals(""))
            {
                cbxDvdGenres.SelectedIndex = -1;
                cbxDvdRayons.SelectedIndex = -1;
                cbxDvdPublics.SelectedIndex = -1;
                txbDvdNumRecherche.Text = "";
                List<Dvd> lesDvdParTitre;
                lesDvdParTitre = lesDvd.FindAll(x => x.Titre.ToLower().Contains(txbDvdTitreRecherche.Text.ToLower()));
                RemplirDvdListe(lesDvdParTitre);
            }
            else
            {
                // si la zone de saisie est vide et aucun élément combo sélectionné, réaffichage de la liste complète
                if (cbxDvdGenres.SelectedIndex < 0 && cbxDvdPublics.SelectedIndex < 0 && cbxDvdRayons.SelectedIndex < 0
                    && txbDvdNumRecherche.Text.Equals(""))
                {
                    RemplirDvdListeComplete();
                }
            }
        }

        /// <summary>
        /// Affichage des informations du dvd sélectionné
        /// </summary>
        /// <param name="dvd">le dvd</param>
        private void AfficheDvdInfos(Dvd dvd)
        {
            txbDvdRealisateur.Text = dvd.Realisateur;
            txbDvdSynopsis.Text = dvd.Synopsis;
            txbDvdImage.Text = dvd.Image;
            txbDvdDuree.Text = dvd.Duree.ToString();
            txbDvdNumero.Text = dvd.Id;
            txbDvdGenre.Text = dvd.Genre;
            txbDvdPublic.Text = dvd.Public;
            txbDvdRayon.Text = dvd.Rayon;
            txbDvdTitre.Text = dvd.Titre;
            string image = dvd.Image;
            try
            {
                pcbDvdImage.Image = Image.FromFile(image);
            }
            catch
            {
                pcbDvdImage.Image = null;
            }
        }

        /// <summary>
        /// Activer les modifications du dvd sélectionné
        /// </summary>
        /// <param name="modifEnCours">modification en cours</param>
        private void ActiverModificationDvd(bool modifEnCours, Dvd dvd)
        {
            txbDvdRealisateur.ReadOnly = !modifEnCours;
            txbDvdSynopsis.ReadOnly = !modifEnCours;
            txbDvdImage.ReadOnly = !modifEnCours;
            txbDvdDuree.ReadOnly = !modifEnCours;
            txbDvdNumero.Enabled = !modifEnCours;
            txbDvdGenre.ReadOnly = !modifEnCours;
            txbDvdPublic.ReadOnly = !modifEnCours;
            txbDvdRayon.ReadOnly = !modifEnCours;
            txbDvdGenre.Visible = !modifEnCours;
            txbDvdPublic.Visible = !modifEnCours;
            txbDvdRayon.Visible = !modifEnCours;
            txbDvdTitre.ReadOnly = !modifEnCours;
            btnEnregistrerDvd.Visible = modifEnCours;
            btnAnnulerDvd.Visible = modifEnCours;
            cbxDvdGenreEdit.Visible = modifEnCours;
            cbxDvdPublicEdit.Visible = modifEnCours;
            cbxDvdRayonEdit.Visible = modifEnCours;
            if (dvd != null)
            {
                cbxDvdGenreEdit.SelectedValue = dvd.IdGenre;
                cbxDvdPublicEdit.SelectedValue = dvd.IdPublic;
                cbxDvdRayonEdit.SelectedValue = dvd.IdRayon;
            } 
            else
            {
                cbxDvdGenreEdit.SelectedValue = "";
                cbxDvdPublicEdit.SelectedValue = "";
                cbxDvdRayonEdit.SelectedValue = "";
            }

        }

        /// <summary>
        /// Vide les zones d'affichage des informations du dvd
        /// </summary>
        private void VideDvdInfos()
        {
            txbDvdRealisateur.Text = "";
            txbDvdSynopsis.Text = "";
            txbDvdImage.Text = "";
            txbDvdDuree.Text = "";
            txbDvdNumero.Text = "";
            txbDvdGenre.Text = "";
            txbDvdPublic.Text = "";
            txbDvdRayon.Text = "";
            txbDvdTitre.Text = "";
            pcbDvdImage.Image = null;
        }

        /// <summary>
        /// Filtre sur le genre
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbxDvdGenres_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxDvdGenres.SelectedIndex >= 0)
            {
                txbDvdTitreRecherche.Text = "";
                txbDvdNumRecherche.Text = "";
                Genre genre = (Genre)cbxDvdGenres.SelectedItem;
                List<Dvd> Dvd = lesDvd.FindAll(x => x.Genre.Equals(genre.Libelle));
                RemplirDvdListe(Dvd);
                cbxDvdRayons.SelectedIndex = -1;
                cbxDvdPublics.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Filtre sur la catégorie de public
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbxDvdPublics_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxDvdPublics.SelectedIndex >= 0)
            {
                txbDvdTitreRecherche.Text = "";
                txbDvdNumRecherche.Text = "";
                Public lePublic = (Public)cbxDvdPublics.SelectedItem;
                List<Dvd> Dvd = lesDvd.FindAll(x => x.Public.Equals(lePublic.Libelle));
                RemplirDvdListe(Dvd);
                cbxDvdRayons.SelectedIndex = -1;
                cbxDvdGenres.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Filtre sur le rayon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbxDvdRayons_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxDvdRayons.SelectedIndex >= 0)
            {
                txbDvdTitreRecherche.Text = "";
                txbDvdNumRecherche.Text = "";
                Rayon rayon = (Rayon)cbxDvdRayons.SelectedItem;
                List<Dvd> Dvd = lesDvd.FindAll(x => x.Rayon.Equals(rayon.Libelle));
                RemplirDvdListe(Dvd);
                cbxDvdGenres.SelectedIndex = -1;
                cbxDvdPublics.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Sur la sélection d'une ligne ou cellule dans le grid
        /// affichage des informations du dvd
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvDvdListe_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDvdListe.CurrentCell != null)
            {
                try
                {
                    this.grpDvdInfos.Text = "Informations détaillées";
                    ActiverModificationDvd(false, null);
                    Dvd dvd = (Dvd)bdgDvdListe.List[bdgDvdListe.Position];
                    AfficheDvdInfos(dvd);
                    lesExemplairesDvd = controller.GetExemplairesRevue(dvd.Id);
                    RemplirExemplairesDvdListe(lesExemplairesDvd);
                }
                catch
                {
                    VideDvdZones();
                }
            }
            else
            {
                VideDvdInfos();
            }
        }

        /// <summary>
        /// Remplit le datagrid des exemplaires du DVD sélectionné.
        /// Colonnes : Numéro, DateAchat, Etat. Tri par défaut : date décroissante.
        /// </summary>
        private void RemplirExemplairesDvdListe(List<Exemplaire> exemplaires)
        {
            bdgExemplairesDvdListe.DataSource = exemplaires;
            dgvExemplaireDvd.DataSource = bdgExemplairesDvdListe;
            dgvExemplaireDvd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvExemplaireDvd.Columns["idEtat"].Visible = false;
            dgvExemplaireDvd.Columns["id"].Visible = false;
            dgvExemplaireDvd.Columns["photo"].Visible = false;
            dgvExemplaireDvd.Columns["numero"].DisplayIndex = 0;
            dgvExemplaireDvd.Columns["dateAchat"].DisplayIndex = 1;
            dgvExemplaireDvd.Columns["etat"].DisplayIndex = 2;
        }

        private void VideExemplairesDvdInfos()
        {
            txbExemplaireIdDvd.Text = "";
            txbExemplaireDateAchatDvd.Text = "";
            txbNumeroExemplaireDvd.Text = "";
            txbExemplaireEtatDvd.Text = "";
        }

        /// <summary>
        /// Sur la sélection d'un exemplaire de DVD : affiche ses infos
        /// </summary>
        private void dgvExemplaireDvdListe_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvExemplaireDvd.CurrentCell != null)
            {
                try
                {
                    this.grpExemplaireInfosDvd.Text = "Informations détaillées";
                    ActiverModificationExemplaireDvd(false, null);
                    Exemplaire exemplaire = (Exemplaire)bdgExemplairesDvdListe.List[bdgExemplairesDvdListe.Position];
                    AfficheExemplaireInfosDvd(exemplaire);
                }
                catch
                {
                    VideExemplairesDvdInfos();
                }
            }
        }

        private void AfficheExemplaireInfosDvd(Exemplaire exemplaire)
        {
            txbExemplaireIdDvd.Text = exemplaire.Id;
            txbExemplaireDateAchatDvd.Text = exemplaire.DateAchat.ToString("dd/MM/yyyy");
            txbNumeroExemplaireDvd.Text = exemplaire.Numero.ToString();
            txbExemplaireEtatDvd.Text = exemplaire.Etat;
        }

        /// <summary>
        /// Active ou désactive le mode modification de l'état d'un exemplaire (DVD)
        /// </summary>
        private void ActiverModificationExemplaireDvd(bool modifEnCours, Exemplaire exemplaire)
        {
            txbExemplaireIdDvd.Enabled = false;
            txbExemplaireEtatDvd.ReadOnly = !modifEnCours;
            btnEnregistrerExemplaireDvd.Visible = modifEnCours;
            btnAnnulerExemplaireDvd.Visible = modifEnCours;
            cbxExemplaireEtatDvdEdit.Visible = modifEnCours;
            txbExemplaireEtatDvd.Visible = !modifEnCours;
            if (exemplaire != null)
                cbxExemplaireEtatDvdEdit.SelectedValue = exemplaire.IdEtat;
        }

        /// <summary>
        /// Tri au clic sur l'en-tête de colonne de la liste des exemplaires (DVD)
        /// </summary>
        private void dgvExemplaireDvdListe_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string col = dgvExemplaireDvd.Columns[e.ColumnIndex].HeaderText;
            List<Exemplaire> sorted = new List<Exemplaire>();
            switch (col)
            {
                case "Numero":
                    sorted = lesExemplairesDvd.OrderBy(o => o.Numero).ToList();
                    break;
                case "DateAchat":
                    sorted = lesExemplairesDvd.OrderByDescending(o => o.DateAchat).ToList();
                    break;
                case "Etat":
                    sorted = lesExemplairesDvd.OrderBy(o => o.Etat).ToList();
                    break;
                case "Photo":
                    sorted = lesExemplairesDvd.OrderBy(o => o.Photo).ToList();
                    break;
            }
            if (sorted.Count > 0)
                RemplirExemplairesDvdListe(sorted);
        }

        private void btnModifierExemplaireDvd_Click(object sender, EventArgs e)
        {
            if (dgvExemplaireDvd.SelectedRows.Count > 0)
            {
                this.grpExemplaireInfosDvd.Text = "Modifier le statut de l'exemplaire";
                Exemplaire exemplaire = (Exemplaire)bdgExemplairesDvdListe.List[bdgExemplairesDvdListe.Position];
                AfficheExemplaireInfosDvd(exemplaire);
                ActiverModificationExemplaireDvd(true, exemplaire);
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }
        }

        private void btnEnregistrerExemplaireDvd_Click(object sender, EventArgs e)
        {
            string idDocument = txbExemplaireIdDvd.Text;
            int numero = int.Parse(txbNumeroExemplaireDvd.Text);
            string idEtat = cbxExemplaireEtatDvdEdit.SelectedValue.ToString();
            string photo = txbExemplairePhotoDvd.Text;
            DateTime dateAchat = DateTime.Parse(txbExemplaireDateAchatDvd.Text);

            Exemplaire exemplaire = new Exemplaire(
                numero,
                dateAchat,
                photo,
                idEtat,
                "",
                idDocument
            );

            bool ok = controller.ModifierEtatExemplaire(exemplaire);
            if (ok)
            {
                if (bdgDvdListe.Current != null)
                {
                    Dvd dvd = (Dvd)bdgDvdListe.List[bdgDvdListe.Position];
                    lesExemplairesDvd = controller.GetExemplairesRevue(dvd.Id);
                    lesExemplairesDvd = lesExemplairesDvd.OrderByDescending(ex => ex.DateAchat).ToList();
                    RemplirExemplairesDvdListe(lesExemplairesDvd);
                }
                ActiverModificationExemplaireDvd(false, null);
                MessageBox.Show("État mis à jour avec succès.", titreFenetreInformation);
            }
            else
            {
                MessageBox.Show("Erreur lors de la mise à jour de l'état.", titreFenetreInformation);
            }
        }

        private void btnAnnulerExemplaireDvd_Click(object sender, EventArgs e)
        {
            ActiverModificationExemplaireDvd(false, null);
            this.grpExemplaireInfosDvd.Text = "Informations détaillées";
        }

        private void btnSupprimerExemplaireDvd_Click(object sender, EventArgs e)
        {
            if (dgvExemplaireDvd.SelectedRows.Count > 0)
            {
                Exemplaire exemplaire = (Exemplaire)bdgExemplairesDvdListe.List[bdgExemplairesDvdListe.Position];
                if (MessageBox.Show("Voulez-vous vraiment supprimer l'exemplaire n°" + exemplaire.Numero + " ?",
                    "Confirmation de suppression", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = controller.SupprimerExemplaire(exemplaire.Id, exemplaire.Numero);
                    if (ok)
                    {
                        Dvd dvd = (Dvd)bdgDvdListe.List[bdgDvdListe.Position];
                        lesExemplairesDvd = controller.GetExemplairesRevue(dvd.Id);
                        lesExemplairesDvd = lesExemplairesDvd.OrderByDescending(ex => ex.DateAchat).ToList();
                        RemplirExemplairesDvdListe(lesExemplairesDvd);
                        VideExemplairesDvdInfos();
                        MessageBox.Show("Exemplaire supprimé.", titreFenetreInformation);
                    }
                    else
                    {
                        MessageBox.Show("Impossible de supprimer l'exemplaire.", titreFenetreInformation);
                    }
                }
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }
        }

        /// <summary>
        /// Sur le clic du bouton d'annulation, affichage de la liste complète des Dvd
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDvdAnnulPublics_Click(object sender, EventArgs e)
        {
            RemplirDvdListeComplete();
        }

        /// <summary>
        /// Sur le clic du bouton d'annulation, affichage de la liste complète des Dvd
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDvdAnnulRayons_Click(object sender, EventArgs e)
        {
            RemplirDvdListeComplete();
        }

        /// <summary>
        /// Sur le clic du bouton d'annulation, affichage de la liste complète des Dvd
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDvdAnnulGenres_Click(object sender, EventArgs e)
        {
            RemplirDvdListeComplete();
        }

        /// <summary>
        /// Affichage de la liste complète des Dvd
        /// et annulation de toutes les recherches et filtres
        /// </summary>
        private void RemplirDvdListeComplete()
        {
            RemplirDvdListe(lesDvd);
            VideDvdZones();
        }

        /// <summary>
        /// vide les zones de recherche et de filtre
        /// </summary>
        private void VideDvdZones()
        {
            cbxDvdGenres.SelectedIndex = -1;
            cbxDvdRayons.SelectedIndex = -1;
            cbxDvdPublics.SelectedIndex = -1;
            txbDvdNumRecherche.Text = "";
            txbDvdTitreRecherche.Text = "";
        }

        /// <summary>
        /// Tri sur les colonnes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvDvdListe_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            VideDvdZones();
            string titreColonne = dgvDvdListe.Columns[e.ColumnIndex].HeaderText;
            List<Dvd> sortedList = new List<Dvd>();
            switch (titreColonne)
            {
                case "Id":
                    sortedList = lesDvd.OrderBy(o => o.Id).ToList();
                    break;
                case "Titre":
                    sortedList = lesDvd.OrderBy(o => o.Titre).ToList();
                    break;
                case "Duree":
                    sortedList = lesDvd.OrderBy(o => o.Duree).ToList();
                    break;
                case "Realisateur":
                    sortedList = lesDvd.OrderBy(o => o.Realisateur).ToList();
                    break;
                case "Genre":
                    sortedList = lesDvd.OrderBy(o => o.Genre).ToList();
                    break;
                case "Public":
                    sortedList = lesDvd.OrderBy(o => o.Public).ToList();
                    break;
                case "Rayon":
                    sortedList = lesDvd.OrderBy(o => o.Rayon).ToList();
                    break;
            }
            RemplirDvdListe(sortedList);
        }
        #endregion

        #region Onglet Revues
        private readonly BindingSource bdgRevuesListe = new BindingSource();
        private List<Revue> lesRevues = new List<Revue>();

        /// <summary>
        /// Ouverture de l'onglet Revues : 
        /// appel des méthodes pour remplir le datagrid des revues et des combos (genre, rayon, public)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabRevues_Enter(object sender, EventArgs e)
        {
            ActiverModificationRevue(false, null);
            lesRevues = controller.GetAllRevues();
            RemplirComboCategorie(controller.GetAllGenres(), bdgGenres, cbxRevuesGenres);
            RemplirComboCategorie(controller.GetAllPublics(), bdgPublics, cbxRevuesPublics);
            RemplirComboCategorie(controller.GetAllRayons(), bdgRayons, cbxRevuesRayons);
            RemplirComboCategorie(controller.GetAllGenres(), bdgGenresEdit, cbxRevueGenreEdit);
            RemplirComboCategorie(controller.GetAllPublics(), bdgPublicsEdit, cbxRevuePublicEdit);
            RemplirComboCategorie(controller.GetAllRayons(), bdgRayonsEdit, cbxRevueRayonEdit);
            RemplirRevuesListeComplete();
        }

        /// <summary>
        /// Remplit le dategrid avec la liste reçue en paramètre
        /// </summary>
        /// <param name="revues"></param>
        private void RemplirRevuesListe(List<Revue> revues)
        {
            bdgRevuesListe.DataSource = revues;
            dgvRevuesListe.DataSource = bdgRevuesListe;
            dgvRevuesListe.Columns["idRayon"].Visible = false;
            dgvRevuesListe.Columns["idGenre"].Visible = false;
            dgvRevuesListe.Columns["idPublic"].Visible = false;
            dgvRevuesListe.Columns["image"].Visible = false;
            dgvRevuesListe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvRevuesListe.Columns["id"].DisplayIndex = 0;
            dgvRevuesListe.Columns["titre"].DisplayIndex = 1;
        }

        /// <summary>
        /// Recherche et affichage de la revue dont on a saisi le numéro.
        /// Si non trouvé, affichage d'un MessageBox.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRevuesNumRecherche_Click(object sender, EventArgs e)
        {
            if (!txbRevuesNumRecherche.Text.Equals(""))
            {
                txbRevuesTitreRecherche.Text = "";
                cbxRevuesGenres.SelectedIndex = -1;
                cbxRevuesRayons.SelectedIndex = -1;
                cbxRevuesPublics.SelectedIndex = -1;
                Revue revue = lesRevues.Find(x => x.Id.Equals(txbRevuesNumRecherche.Text));
                if (revue != null)
                {
                    List<Revue> revues = new List<Revue>() { revue };
                    RemplirRevuesListe(revues);
                }
                else
                {
                    MessageBox.Show("numéro introuvable");
                    RemplirRevuesListeComplete();
                }
            }
            else
            {
                RemplirRevuesListeComplete();
            }
        }

        /// <summary>
        /// Recherche et affichage des revues dont le titre matche acec la saisie.
        /// Cette procédure est exécutée à chaque ajout ou suppression de caractère
        /// dans le textBox de saisie.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txbRevuesTitreRecherche_TextChanged(object sender, EventArgs e)
        {
            if (!txbRevuesTitreRecherche.Text.Equals(""))
            {
                cbxRevuesGenres.SelectedIndex = -1;
                cbxRevuesRayons.SelectedIndex = -1;
                cbxRevuesPublics.SelectedIndex = -1;
                txbRevuesNumRecherche.Text = "";
                List<Revue> lesRevuesParTitre;
                lesRevuesParTitre = lesRevues.FindAll(x => x.Titre.ToLower().Contains(txbRevuesTitreRecherche.Text.ToLower()));
                RemplirRevuesListe(lesRevuesParTitre);
            }
            else
            {
                // si la zone de saisie est vide et aucun élément combo sélectionné, réaffichage de la liste complète
                if (cbxRevuesGenres.SelectedIndex < 0 && cbxRevuesPublics.SelectedIndex < 0 && cbxRevuesRayons.SelectedIndex < 0
                    && txbRevuesNumRecherche.Text.Equals(""))
                {
                    RemplirRevuesListeComplete();
                }
            }
        }

        /// <summary>
        /// Affichage des informations de la revue sélectionné
        /// </summary>
        /// <param name="revue">la revue</param>
        private void AfficheRevuesInfos(Revue revue)
        { 
            txbRevuesPeriodicite.Text = revue.Periodicite;
            txbRevuesImage.Text = revue.Image;
            txbRevuesDateMiseADispo.Text = revue.DelaiMiseADispo.ToString();
            txbRevuesNumero.Text = revue.Id;
            txbRevuesGenre.Text = revue.Genre;
            txbRevuesPublic.Text = revue.Public;
            txbRevuesRayon.Text = revue.Rayon;
            txbRevuesTitre.Text = revue.Titre;
            string image = revue.Image;
            try
            {
                pcbRevuesImage.Image = Image.FromFile(image);
            }
            catch
            {
                pcbRevuesImage.Image = null;
            }
        }
        
        /// <summary>
        /// Activer modification des informations de la revue sélectionné
        /// </summary>
        /// <param name="modifEnCours">modification en cours</param>
        private void ActiverModificationRevue(bool modifEnCours, Revue revue)
        {
            txbRevuesPeriodicite.ReadOnly = !modifEnCours;
            txbRevuesImage.ReadOnly = !modifEnCours;
            txbRevuesDateMiseADispo.ReadOnly = !modifEnCours;
            txbRevuesNumero.Enabled = !modifEnCours;
            txbRevuesGenre.ReadOnly = !modifEnCours;
            txbRevuesPublic.ReadOnly = !modifEnCours;
            txbRevuesRayon.ReadOnly = !modifEnCours;
            txbRevuesGenre.Visible = !modifEnCours;
            txbRevuesPublic.Visible = !modifEnCours;
            txbRevuesRayon.Visible = !modifEnCours;
            txbRevuesTitre.ReadOnly = !modifEnCours;
            btnEnregistrerRevue.Visible = modifEnCours;
            btnAnnulerRevue.Visible = modifEnCours;
            cbxRevueGenreEdit.Visible = modifEnCours;
            cbxRevuePublicEdit.Visible = modifEnCours;
            cbxRevueRayonEdit.Visible = modifEnCours;
            if (revue != null)
            {
                cbxRevueGenreEdit.SelectedValue = revue.IdGenre;
                cbxRevuePublicEdit.SelectedValue = revue.IdPublic;
                cbxRevueRayonEdit.SelectedValue = revue.IdRayon;
            }
            else
            {
                cbxRevueGenreEdit.SelectedValue = "";
                cbxRevuePublicEdit.SelectedValue = "";
                cbxRevueRayonEdit.SelectedValue = "";
            }
        }

        /// <summary>
        /// Vide les zones d'affichage des informations de la reuve
        /// </summary>
        private void VideRevuesInfos()
        {
            txbRevuesPeriodicite.Text = "";
            txbRevuesImage.Text = "";
            txbRevuesDateMiseADispo.Text = "";
            txbRevuesNumero.Text = "";
            txbRevuesGenre.Text = "";
            txbRevuesPublic.Text = "";
            txbRevuesRayon.Text = "";
            txbRevuesTitre.Text = "";
            pcbRevuesImage.Image = null;
        }

        /// <summary>
        /// Filtre sur le genre
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbxRevuesGenres_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxRevuesGenres.SelectedIndex >= 0)
            {
                txbRevuesTitreRecherche.Text = "";
                txbRevuesNumRecherche.Text = "";
                Genre genre = (Genre)cbxRevuesGenres.SelectedItem;
                List<Revue> revues = lesRevues.FindAll(x => x.Genre.Equals(genre.Libelle));
                RemplirRevuesListe(revues);
                cbxRevuesRayons.SelectedIndex = -1;
                cbxRevuesPublics.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Filtre sur la catégorie de public
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbxRevuesPublics_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxRevuesPublics.SelectedIndex >= 0)
            {
                txbRevuesTitreRecherche.Text = "";
                txbRevuesNumRecherche.Text = "";
                Public lePublic = (Public)cbxRevuesPublics.SelectedItem;
                List<Revue> revues = lesRevues.FindAll(x => x.Public.Equals(lePublic.Libelle));
                RemplirRevuesListe(revues);
                cbxRevuesRayons.SelectedIndex = -1;
                cbxRevuesGenres.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Filtre sur le rayon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbxRevuesRayons_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxRevuesRayons.SelectedIndex >= 0)
            {
                txbRevuesTitreRecherche.Text = "";
                txbRevuesNumRecherche.Text = "";
                Rayon rayon = (Rayon)cbxRevuesRayons.SelectedItem;
                List<Revue> revues = lesRevues.FindAll(x => x.Rayon.Equals(rayon.Libelle));
                RemplirRevuesListe(revues);
                cbxRevuesGenres.SelectedIndex = -1;
                cbxRevuesPublics.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Sur la sélection d'une ligne ou cellule dans le grid
        /// affichage des informations de la revue
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvRevuesListe_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRevuesListe.CurrentCell != null)
            {
                try
                {
                    this.grpRevuesInfos.Text = "Informations détaillées";
                    ActiverModificationRevue(false, null);
                    Revue revue = (Revue)bdgRevuesListe.List[bdgRevuesListe.Position];
                    AfficheRevuesInfos(revue);
                }
                catch
                {
                    VideRevuesZones();
                }
            }
            else
            {
                VideRevuesInfos();
            }
        }

        /// <summary>
        /// Sur le clic du bouton d'annulation, affichage de la liste complète des revues
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRevuesAnnulPublics_Click(object sender, EventArgs e)
        {
            RemplirRevuesListeComplete();
        }

        /// <summary>
        /// Sur le clic du bouton d'annulation, affichage de la liste complète des revues
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRevuesAnnulRayons_Click(object sender, EventArgs e)
        {
            RemplirRevuesListeComplete();
        }

        /// <summary>
        /// Sur le clic du bouton d'annulation, affichage de la liste complète des revues
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRevuesAnnulGenres_Click(object sender, EventArgs e)
        {
            RemplirRevuesListeComplete();
        }

        /// <summary>
        /// Affichage de la liste complète des revues
        /// et annulation de toutes les recherches et filtres
        /// </summary>
        private void RemplirRevuesListeComplete()
        {
            RemplirRevuesListe(lesRevues);
            VideRevuesZones();
        }

        /// <summary>
        /// vide les zones de recherche et de filtre
        /// </summary>
        private void VideRevuesZones()
        {
            cbxRevuesGenres.SelectedIndex = -1;
            cbxRevuesRayons.SelectedIndex = -1;
            cbxRevuesPublics.SelectedIndex = -1;
            txbRevuesNumRecherche.Text = "";
            txbRevuesTitreRecherche.Text = "";
        }

        /// <summary>
        /// Tri sur les colonnes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvRevuesListe_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            VideRevuesZones();
            string titreColonne = dgvRevuesListe.Columns[e.ColumnIndex].HeaderText;
            List<Revue> sortedList = new List<Revue>();
            switch (titreColonne)
            {
                case "Id":
                    sortedList = lesRevues.OrderBy(o => o.Id).ToList();
                    break;
                case "Titre":
                    sortedList = lesRevues.OrderBy(o => o.Titre).ToList();
                    break;
                case "Periodicite":
                    sortedList = lesRevues.OrderBy(o => o.Periodicite).ToList();
                    break;
                case "DelaiMiseADispo":
                    sortedList = lesRevues.OrderBy(o => o.DelaiMiseADispo).ToList();
                    break;
                case "Genre":
                    sortedList = lesRevues.OrderBy(o => o.Genre).ToList();
                    break;
                case "Public":
                    sortedList = lesRevues.OrderBy(o => o.Public).ToList();
                    break;
                case "Rayon":
                    sortedList = lesRevues.OrderBy(o => o.Rayon).ToList();
                    break;
            }
            RemplirRevuesListe(sortedList);
        }
        #endregion

        #region Onglet Paarutions
        private readonly BindingSource bdgExemplairesListe = new BindingSource();
        private List<Exemplaire> lesExemplaires = new List<Exemplaire>();
        const string ETATNEUF = "00001";
        private List<Exemplaire> lesExemplairesRevue = new List<Exemplaire>();

        /// <summary>
        /// Ouverture de l'onglet : récupère le revues et vide tous les champs.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tabReceptionRevue_Enter(object sender, EventArgs e)
        {
            lesRevues = controller.GetAllRevues();
            txbReceptionRevueNumero.Text = "";
            RemplirComboCategorie(controller.GetAllEtats(), bdgEtatsRevue, cbxExemplaireEtatRevueEdit);
        }

        /// <summary>
        /// Remplit le dategrid des exemplaires avec la liste reçue en paramètre
        /// </summary>
        /// <param name="exemplaires">liste d'exemplaires</param>
        private void RemplirReceptionExemplairesListe(List<Exemplaire> exemplaires)
        {
            if (exemplaires != null)
            {
                bdgExemplairesListe.DataSource = exemplaires;
                dgvReceptionExemplairesListe.DataSource = bdgExemplairesListe;
                dgvReceptionExemplairesListe.Columns["idEtat"].Visible = false;
                dgvReceptionExemplairesListe.Columns["photo"].Visible = false;
                dgvReceptionExemplairesListe.Columns["id"].Visible = false;
                dgvReceptionExemplairesListe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvReceptionExemplairesListe.Columns["numero"].DisplayIndex = 0;
                dgvReceptionExemplairesListe.Columns["dateAchat"].DisplayIndex = 1;
            }
            else
            {
                bdgExemplairesListe.DataSource = null;
            }
        }

        /// <summary>
        /// Recherche d'un numéro de revue et affiche ses informations
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReceptionRechercher_Click(object sender, EventArgs e)
        {
            if (!txbReceptionRevueNumero.Text.Equals(""))
            {
                Revue revue = lesRevues.Find(x => x.Id.Equals(txbReceptionRevueNumero.Text));
                if (revue != null)
                {
                    AfficheReceptionRevueInfos(revue);
                }
                else
                {
                    MessageBox.Show("numéro introuvable");
                }
            }
        }

        /// <summary>
        /// Si le numéro de revue est modifié, la zone de l'exemplaire est vidée et inactive
        /// les informations de la revue son aussi effacées
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txbReceptionRevueNumero_TextChanged(object sender, EventArgs e)
        {
            txbReceptionRevuePeriodicite.Text = "";
            txbReceptionRevueImage.Text = "";
            txbReceptionRevueDelaiMiseADispo.Text = "";
            txbReceptionRevueGenre.Text = "";
            txbReceptionRevuePublic.Text = "";
            txbReceptionRevueRayon.Text = "";
            txbReceptionRevueTitre.Text = "";
            pcbReceptionRevueImage.Image = null;
            RemplirReceptionExemplairesListe(null);
            AccesReceptionExemplaireGroupBox(false);
        }

        /// <summary>
        /// Affichage des informations de la revue sélectionnée et les exemplaires
        /// </summary>
        /// <param name="revue">la revue</param>
        private void AfficheReceptionRevueInfos(Revue revue)
        {
            // informations sur la revue
            txbReceptionRevuePeriodicite.Text = revue.Periodicite;
            txbReceptionRevueImage.Text = revue.Image;
            txbReceptionRevueDelaiMiseADispo.Text = revue.DelaiMiseADispo.ToString();
            txbReceptionRevueNumero.Text = revue.Id;
            txbReceptionRevueGenre.Text = revue.Genre;
            txbReceptionRevuePublic.Text = revue.Public;
            txbReceptionRevueRayon.Text = revue.Rayon;
            txbReceptionRevueTitre.Text = revue.Titre;
            string image = revue.Image;
            try
            {
                pcbReceptionRevueImage.Image = Image.FromFile(image);
            }
            catch
            {
                pcbReceptionRevueImage.Image = null;
            }
            // affiche la liste des exemplaires de la revue
            AfficheReceptionExemplairesRevue();
        }

        /// <summary>
        /// Récupère et affiche les exemplaires d'une revue
        /// </summary>
        private void AfficheReceptionExemplairesRevue()
        {
            string idDocuement = txbReceptionRevueNumero.Text;
            lesExemplaires = controller.GetExemplairesRevue(idDocuement);
            RemplirReceptionExemplairesListe(lesExemplaires);
            AccesReceptionExemplaireGroupBox(true);
        }

        /// <summary>
        /// Permet ou interdit l'accès à la gestion de la réception d'un exemplaire
        /// et vide les objets graphiques
        /// </summary>
        /// <param name="acces">true ou false</param>
        private void AccesReceptionExemplaireGroupBox(bool acces)
        {
            grpReceptionExemplaire.Enabled = acces;
            txbReceptionExemplaireImage.Text = "";
            txbReceptionExemplaireNumero.Text = "";
            pcbReceptionExemplaireImage.Image = null;
            dtpReceptionExemplaireDate.Value = DateTime.Now;
        }

        /// <summary>
        /// Recherche image sur disque (pour l'exemplaire à insérer)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReceptionExemplaireImage_Click(object sender, EventArgs e)
        {
            string filePath = "";
            OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                // positionnement à la racine du disque où se trouve le dossier actuel
                InitialDirectory = Path.GetPathRoot(Environment.CurrentDirectory),
                Filter = "Files|*.jpg;*.bmp;*.jpeg;*.png;*.gif"
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;
            }
            txbReceptionExemplaireImage.Text = filePath;
            try
            {
                pcbReceptionExemplaireImage.Image = Image.FromFile(filePath);
            }
            catch
            {
                pcbReceptionExemplaireImage.Image = null;
            }
        }

        /// <summary>
        /// Enregistrement du nouvel exemplaire
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReceptionExemplaireValider_Click(object sender, EventArgs e)
        {
            if (!txbReceptionExemplaireNumero.Text.Equals(""))
            {
                try
                {
                    int numero = int.Parse(txbReceptionExemplaireNumero.Text);
                    DateTime dateAchat = dtpReceptionExemplaireDate.Value;
                    string photo = txbReceptionExemplaireImage.Text;
                    string idEtat = ETATNEUF;
                    string idDocument = txbReceptionRevueNumero.Text;
                    Exemplaire exemplaire = new Exemplaire(numero, dateAchat, photo, idEtat, "", idDocument);
                    if (controller.CreerExemplaire(exemplaire))
                    {
                        AfficheReceptionExemplairesRevue();
                    }
                    else
                    {
                        MessageBox.Show("numéro de publication déjà existant", "Erreur");
                    }
                }
                catch
                {
                    MessageBox.Show("le numéro de parution doit être numérique", "Information");
                    txbReceptionExemplaireNumero.Text = "";
                    txbReceptionExemplaireNumero.Focus();
                }
            }
            else
            {
                MessageBox.Show("numéro de parution obligatoire", "Information");
            }
        }

        /// <summary>
        /// Tri sur une colonne
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvExemplairesListe_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string titreColonne = dgvReceptionExemplairesListe.Columns[e.ColumnIndex].HeaderText;
            List<Exemplaire> sortedList = new List<Exemplaire>();
            switch (titreColonne)
            {
                case "Numero":
                    sortedList = lesExemplaires.OrderBy(o => o.Numero).Reverse().ToList();
                    break;
                case "DateAchat":
                    sortedList = lesExemplaires.OrderBy(o => o.DateAchat).Reverse().ToList();
                    break;
                case "Photo":
                    sortedList = lesExemplaires.OrderBy(o => o.Photo).ToList();
                    break;
            }
            RemplirReceptionExemplairesListe(sortedList);
        }

        /// <summary>
        /// affichage de l'image de l'exemplaire suite à la sélection d'un exemplaire dans la liste
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgvReceptionExemplairesListe_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReceptionExemplairesListe.CurrentCell != null)
            {
                Exemplaire exemplaire = (Exemplaire)bdgExemplairesListe.List[bdgExemplairesListe.Position];
                try
                {
                    this.grpExemplaireInfosRevue.Text = "Informations détaillées";
                    ActiverModificationExemplaireRevue(false, null);
                    AfficheExemplaireInfosRevue(exemplaire);

                }
                catch 
                {
                    VideExemplairesRevueInfos();
                }
                string image = exemplaire.Photo;
                try
                {
                    pcbReceptionExemplaireRevueImage.Image = Image.FromFile(image);
                }
                catch
                {
                    pcbReceptionExemplaireRevueImage.Image = null;
                }
            }
            else
            {
                pcbReceptionExemplaireRevueImage.Image = null;
            }
        }

        /// <summary>
        /// Sur la sélection d'un exemplaire de DVD : affiche ses infos
        /// </summary>
        private void dgvReceptionExemplairesListeListe_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReceptionExemplairesListe.CurrentCell != null)
            {
                try
                {
                    this.grpExemplaireInfosRevue.Text = "Informations détaillées";
                    ActiverModificationExemplaireRevue(false, null);
                    Exemplaire exemplaire = (Exemplaire)bdgExemplairesListe.List[bdgExemplairesListe.Position];
                    AfficheExemplaireInfosRevue(exemplaire);
                }
                catch
                {
                    VideExemplairesRevueInfos();
                }
            }
        }

        private void VideExemplairesRevueInfos()
        {
            txbExemplaireIdRevue.Text = "";
            txbExemplaireDateAchatRevue.Text = "";
            txbNumeroExemplaireRevue.Text = "";
            txbExemplaireEtatRevue.Text = "";
        }

        private void AfficheExemplaireInfosRevue(Exemplaire exemplaire)
        {
            txbExemplaireIdRevue.Text = exemplaire.Id;
            txbExemplaireDateAchatRevue.Text = exemplaire.DateAchat.ToString("dd/MM/yyyy");
            txbNumeroExemplaireRevue.Text = exemplaire.Numero.ToString();
            txbExemplaireEtatRevue.Text = exemplaire.Etat;
        }

        /// <summary>
        /// Active ou désactive le mode modification de l'état d'un exemplaire (DVD)
        /// </summary>
        private void ActiverModificationExemplaireRevue(bool modifEnCours, Exemplaire exemplaire)
        {
            txbExemplaireIdRevue.Enabled = false;
            txbExemplaireEtatRevue.ReadOnly = !modifEnCours;
            btnEnregistrerExemplaireRevue.Visible = modifEnCours;
            btnAnnulerExemplaireRevue.Visible = modifEnCours;
            cbxExemplaireEtatRevueEdit.Visible = modifEnCours;
            txbExemplaireEtatRevue.Visible = !modifEnCours;
            if (exemplaire != null)
                cbxExemplaireEtatRevueEdit.SelectedValue = exemplaire.IdEtat;
        }

        private void btnModifierExemplaireRevue_Click(object sender, EventArgs e)
        {
            if (dgvReceptionExemplairesListe.SelectedRows.Count > 0)
            {
                this.grpExemplaireInfosRevue.Text = "Modifier le statut de l'exemplaire";
                Exemplaire exemplaire = (Exemplaire)bdgExemplairesListe.List[bdgExemplairesListe.Position];
                AfficheExemplaireInfosRevue(exemplaire);
                ActiverModificationExemplaireRevue(true, exemplaire);
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }
        }

        private void btnEnregistrerExemplaireRevue_Click(object sender, EventArgs e)
        {
            string idDocument = txbExemplaireIdRevue.Text;
            int numero = int.Parse(txbNumeroExemplaireRevue.Text);
            string idEtat = cbxExemplaireEtatRevueEdit.SelectedValue.ToString();
            string photo = txbExemplairePhotoRevue.Text;
            DateTime dateAchat = DateTime.Parse(txbExemplaireDateAchatRevue.Text);

            Exemplaire exemplaire = new Exemplaire(
                numero,
                dateAchat,
                photo,
                idEtat,
                "",
                idDocument
            );

            bool ok = controller.ModifierEtatExemplaire(exemplaire);
            if (ok)
            {
                lesExemplairesRevue = controller.GetExemplairesRevue(txbReceptionRevueNumero.Text);
                RemplirReceptionExemplairesListe(lesExemplairesRevue);
                ActiverModificationExemplaireRevue(false, null);
                MessageBox.Show("État mis à jour avec succès.", titreFenetreInformation);
            }
            else
            {
                MessageBox.Show("Erreur lors de la mise à jour de l'état.", titreFenetreInformation);
            }
        }

        private void btnAnnulerExemplaireRevue_Click(object sender, EventArgs e)
        {
            ActiverModificationExemplaireRevue(false, null);
            this.grpExemplaireInfosRevue.Text = "Informations détaillées";
        }

        private void btnSupprimerExemplaireRevue_Click(object sender, EventArgs e)
        {
            if (dgvReceptionExemplairesListe.SelectedRows.Count > 0)
            {
                Exemplaire exemplaire = (Exemplaire)bdgExemplairesListe.List[bdgExemplairesListe.Position];
                if (MessageBox.Show("Voulez-vous vraiment supprimer l'exemplaire n°" + exemplaire.Numero + " ?",
                    "Confirmation de suppression", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = controller.SupprimerExemplaire(exemplaire.Id, exemplaire.Numero);
                    if (ok)
                    {
                        lesExemplairesRevue = controller.GetExemplairesRevue(txbReceptionRevueNumero.Text);
                        RemplirReceptionExemplairesListe(lesExemplairesRevue);
                        VideExemplairesRevueInfos();
                        MessageBox.Show("Exemplaire supprimé.", titreFenetreInformation);
                    }
                    else
                    {
                        MessageBox.Show("Impossible de supprimer l'exemplaire.", titreFenetreInformation);
                    }
                }
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }
        }
        #endregion


        private void btnAjoutRevue_Click(object sender, EventArgs e)
        {
            VideRevuesInfos();
            modeAjoutRevue = true;
            this.grpRevuesInfos.Text = "Ajouter une revue";
            ActiverModificationRevue(true, null);
            String id = Guid.NewGuid().ToString("N").Substring(0, 10);
            txbRevuesNumero.Text = id;
        }

        private void btnAjoutLivre_Click(object sender, EventArgs e)
        {
            VideLivresInfos();
            modeAjoutLivre = true;
            this.grpLivresInfos.Text = "Ajouter un livre";
            ActiverModificationLivre(true, null);
            String id = Guid.NewGuid().ToString("N").Substring(0,10);
            txbLivresNumero.Text = id;
        }

        private void btnAjoutDvd_Click(object sender, EventArgs e)
        {
            VideDvdInfos();
            modeAjoutDvd = true;
            this.grpDvdInfos.Text = "Ajouter un dvd";
            ActiverModificationDvd(true, null);
            String id = Guid.NewGuid().ToString("N").Substring(0, 10);
            txbDvdNumero.Text = id;
        }

        private void btnModifierLivre_Click(object sender, EventArgs e)
        {
            if (dgvLivresListe.SelectedRows.Count > 0)
            {
                modeAjoutLivre = false;
                this.grpLivresInfos.Text = "Modifier un livre";
                Livre livre = (Livre)bdgLivresListe.List[bdgLivresListe.Position];
                AfficheLivresInfos(livre);
                ActiverModificationLivre(true, livre);
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }
        }

        private void btnModifierDvd_Click(object sender, EventArgs e)
        {
            if (dgvDvdListe.SelectedRows.Count > 0)
            {
                modeAjoutDvd = false;
                this.grpDvdInfos.Text = "Modifier un dvd";
                Dvd dvd = (Dvd)bdgDvdListe.List[bdgDvdListe.Position];
                AfficheDvdInfos(dvd);
                ActiverModificationDvd(true, dvd);
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }
        }

        private void btnModifierRevue_Click(object sender, EventArgs e)
        {
            if (dgvRevuesListe.SelectedRows.Count > 0)
            {
                modeAjoutRevue = false;
                this.grpRevuesInfos.Text = "Modifier une revue";
                Revue revue = (Revue)bdgRevuesListe.List[bdgRevuesListe.Position];
                AfficheRevuesInfos(revue);
                ActiverModificationRevue(true, revue);
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }
        }


        /// <summary>
        /// Titre des fenêtres d'information
        /// </summary>
        private readonly String titreFenetreInformation = "Information";

        private void btnSupprimerRevue_Click(object sender, EventArgs e)
        {
            if (dgvRevuesListe.SelectedRows.Count > 0)
            {
                Revue revue = (Revue)bdgRevuesListe.List[bdgRevuesListe.Position];
                if (MessageBox.Show("Voulez-vous vraiment supprimer la revue " + revue.Titre + " ?", "Confirmation de suppression", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = controller.SupprimerRevue(revue);
                    if (ok)
                    {
                        lesRevues = controller.GetAllRevues();
                        RemplirRevuesListeComplete();
                        MessageBox.Show("Revue supprimée");
                    }
                    else
                    {
                        MessageBox.Show("Impossible de supprimer la revue. Vérifiez qu'elle n'est pas utilisée dans des exemplaires ou commandes.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }
        }

        private void btnSupprimerDvd_Click(object sender, EventArgs e)
        {
            if (dgvDvdListe.SelectedRows.Count > 0)
            {
                Dvd dvd = (Dvd)bdgDvdListe.List[bdgDvdListe.Position];
                if (MessageBox.Show("Voulez-vous vraiment supprimer le Dvd " + dvd.Titre + " ?", "Confirmation de suppression", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = controller.SupprimerDvd(dvd);
                    if (ok)
                    {
                        lesDvd = controller.GetAllDvd();
                        RemplirDvdListeComplete();
                        MessageBox.Show("Dvd supprimé");
                    }
                    else
                    {
                        MessageBox.Show("Impossible de supprimer le dvd. Vérifiez qu'il n'est pas utilisé dans des exemplaires ou commandes.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }

        }

        private void btnSupprimerLivre_Click(object sender, EventArgs e)
        {
            if (dgvLivresListe.SelectedRows.Count > 0)
            {
                Livre livre = (Livre)bdgLivresListe.List[bdgLivresListe.Position];
                if (MessageBox.Show("Voulez-vous vraiment supprimer le livre " + livre.Titre + " ?", "Confirmation de suppression", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = controller.SupprimerLivre(livre);
                    if (ok)
                    {
                        lesLivres = controller.GetAllLivres();
                        RemplirLivresListeComplete();
                        MessageBox.Show("Livre supprimé");
                    }
                    else
                    {
                        MessageBox.Show("Impossible de supprimer le livre. Vérifiez qu'il n'est pas utilisé dans des exemplaires ou commandes.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.", titreFenetreInformation);
            }
        }

        private void btnEnregistrerLivre_Click(object sender, EventArgs e)
        {
            string id = txbLivresNumero.Text;
            string titre = txbLivresTitre.Text;
            string image = txbLivresImage.Text;
            string isbn = txbLivresIsbn.Text;
            string auteur = txbLivresAuteur.Text;
            string collection = txbLivresCollection.Text;

            string idGenre = cbxLivreGenreEdit.SelectedValue.ToString();
            string idPublic = cbxLivrePublicEdit.SelectedValue.ToString();
            string idRayon = cbxLivreRayonEdit.SelectedValue.ToString();
            
            Livre livre = new Livre(id,titre,image,isbn,auteur,collection,idGenre,"",idPublic,"",idRayon,"");
            bool ok;

            if (modeAjoutLivre)
            {
                ok = controller.CreerLivre(livre);
            }
            else
            {
                ok = controller.ModifierLivre(livre);
            }

            if (ok)
            {
                lesLivres = controller.GetAllLivres();
                RemplirLivresListeComplete();
                ActiverModificationLivre(false, null);
            }
            else
            {
                MessageBox.Show("Erreur lors de l'enregistrement");
            }
        }

        private void btnCommandesLivre_Click(object sender, EventArgs e)
        {
            FrmCommande frm = new FrmCommande();
            frm.lesLivres = lesLivres;
            frm.ShowDialog();
        }

        private void btnCommandesDvd_Click(object sender, EventArgs e)
        {
                FrmCommandeDvd frm = new FrmCommandeDvd();
                frm.lesDvds = lesDvd;
                frm.ShowDialog();
        }

        private void btnCommandesRevue_Click(object sender, EventArgs e)
        {

                FrmCommandeRevue frm = new FrmCommandeRevue();
                frm.lesRevues = lesRevues;
                frm.ShowDialog();
        }
    }
}
