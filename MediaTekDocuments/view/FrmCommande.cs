using MediaTekDocuments.controller;
using MediaTekDocuments.model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaTekDocuments.view
{
    public partial class FrmCommande : Form
    {
        private readonly FrmMediatekController controller;
        private readonly BindingSource bdgCommandeListe = new BindingSource();
        private readonly BindingSource bdgSuivis = new BindingSource();
        private List<CommandeDocument> lesCommandes = new List<CommandeDocument>();
        public List<Livre> lesLivres = new List<Livre>();
        private bool modeAjoutCommande = false;

        public FrmCommande()
        {
            InitializeComponent();
            this.controller = new FrmMediatekController();
            lesLivres = controller.GetAllLivres();
            List<CommandeDocument> allCommandes = controller.GetAllCommandes();
            lesCommandes = allCommandes.Where(c => lesLivres.Any(l => l.Id.Equals(c.IdLivreDvd))).ToList();
            RemplirComboCategorie(controller.GetAllSuivis(), bdgSuivis, cbxCommandeSuiviEdit);
            RemplirCommandesListeComplete();
            ActiverModificationCommande(false, null);
        }

        /// <summary>
        /// Affichage de la liste complète des commandes
        /// et annulation de toutes les recherches et filtres
        /// </summary>
        private void RemplirCommandesListeComplete()
        {
            RemplirCommandesListe(lesCommandes);
            //VideZones();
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

        /// <summary>
        /// Remplit le dategrid avec la liste reçue en paramètre
        /// </summary>
        /// <param name="commandes">liste de commandes</param>
        private void RemplirCommandesListe(List<CommandeDocument> commandes)
        {
            bdgCommandeListe.DataSource = commandes;
            dgvCommandesListe.DataSource = bdgCommandeListe;
            dgvCommandesListe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvCommandesListe.Columns["id"].DisplayIndex = 0;
            dgvCommandesListe.Columns["idSuivi"].Visible = false;
            dgvCommandesListe.Columns["idLivreDvd"].HeaderText = "N° livre";
            dgvCommandesListe.Columns["dateCommande"].HeaderText = "Date";
            dgvCommandesListe.Columns["nbExemplaire"].HeaderText = "Quantité";
        }


        /// <summary>
        /// Vide les zones d'affichage des informations du livre
        /// </summary>
        private void VideCommandeInfos()
        {
            txbCommandeNumero.Text = "";
            txbCommandeDate.Text = "";
            txbCommandeMontant.Text = "";
            txbCommandeSuivi.Text = "";
            txbCommandeExemplaires.Text = "";
            txbCommandeLivreNumero.Text = "";
        }

        /// <summary>
        /// Activer les modifications de la commande sélectionnée
        /// </summary>
        /// <param name="modifEnCours">modification en cours</param>
        private void ActiverModificationCommande(bool modifEnCours, CommandeDocument commande)
        {
            txbCommandeNumero.Enabled = false;
            txbCommandeDate.ReadOnly = !modifEnCours;
            txbCommandeMontant.ReadOnly = !modifEnCours;
            txbCommandeSuivi.ReadOnly = !modifEnCours;
            txbCommandeExemplaires.ReadOnly = !modifEnCours;
            txbCommandeLivreNumero.ReadOnly = !modifEnCours;
            btnEnregistrerCommande.Visible = modifEnCours;
            btnAnnulerCommande.Visible = modifEnCours;
            cbxCommandeSuiviEdit.Visible = modifEnCours;
            dateCommande.Visible = modifEnCours;
            numCommandeMontant.Visible = modifEnCours;
            numCommandeExemplaires.Visible = modifEnCours;
            txbCommandeDate.Visible = !modifEnCours;
            txbCommandeMontant.Visible = !modifEnCours;
            txbCommandeSuivi.Visible = !modifEnCours;
            txbCommandeExemplaires.Visible = !modifEnCours;
            if (commande != null)
            {
                cbxCommandeSuiviEdit.SelectedValue = commande.IdSuivi;
                dateCommande.Value = commande.DateCommande;
                numCommandeExemplaires.Value = commande.NbExemplaire;
                numCommandeMontant.Value = (decimal)commande.Montant;
                dateCommande.Enabled = false;
                numCommandeMontant.Enabled = false;
                numCommandeExemplaires.Enabled = false;
                txbCommandeLivreNumero.Enabled = false;
            }
            else
            {
                cbxCommandeSuiviEdit.SelectedValue = "1";
            }
        }

        private void DgvCommandesListe_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCommandesListe.CurrentCell != null)
            {
                try
                {
                    this.grpCommandeInfos.Text = "Informations détaillées";
                    ActiverModificationCommande(false, null);
                    CommandeDocument cmd = (CommandeDocument)bdgCommandeListe.List[bdgCommandeListe.Position];
                    AfficheCommandeInfos(cmd);
                    Livre livre = lesLivres.Find(x => x.Id.Equals(cmd.IdLivreDvd));
                    if (livre != null)
                    {
                        AfficheLivresInfos(livre);
                    }
                }
                catch
                {
                    VideCommandeInfos();
                }
            }
        }

        private void DgvCommandesListe_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string col = dgvCommandesListe.Columns[e.ColumnIndex].HeaderText;

            List<CommandeDocument> sorted = new List<CommandeDocument>();

            switch (col)
            {
                case "Id":
                    sorted = lesCommandes.OrderBy(c => c.Id).ToList();
                    break;
                case "N° livre":
                    sorted = lesCommandes.OrderBy(c => c.IdLivreDvd).ToList();
                    break;
                case "Date":
                    sorted = lesCommandes.OrderByDescending(c => c.DateCommande).ToList();
                    break;
                case "Montant":
                    sorted = lesCommandes.OrderBy(c => c.Montant).ToList();
                    break;
                case "Quantité":
                    sorted = lesCommandes.OrderBy(c => c.NbExemplaire).ToList();
                    break;
                case "Suivi":
                    sorted = lesCommandes.OrderBy(c => c.Suivi).ToList();
                    break;
            }

            RemplirCommandesListe(sorted);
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

        }

        private void AfficheCommandeInfos(CommandeDocument cmd)
        {
            txbCommandeNumero.Text = cmd.Id;
            txbCommandeDate.Text = cmd.DateCommande.ToString("dd/MM/yyyy");
            txbCommandeMontant.Text = cmd.Montant.ToString();
            txbCommandeExemplaires.Text = cmd.NbExemplaire.ToString();
            txbCommandeSuivi.Text = cmd.Suivi;
            txbCommandeLivreNumero.Text = cmd.IdLivreDvd;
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
                CommandeDocument commande = lesCommandes.Find(x => x.IdLivreDvd.Equals(txbLivresNumRecherche.Text));
                if (commande != null)
                {
                    List<CommandeDocument> commandes = new List<CommandeDocument>() { commande };
                    RemplirCommandesListe(commandes);
                }
                else
                {
                    MessageBox.Show("numéro introuvable");
                    RemplirCommandesListeComplete();
                }
            }
            else
            {
                RemplirCommandesListeComplete();
            }
        }

        private void btnAjoutCommande_Click(object sender, EventArgs e)
        {
            VideCommandeInfos();
            modeAjoutCommande = true;
            grpCommandeInfos.Text = "Ajouter une commande";
            ActiverModificationCommande(true, null);

            // 5 caractères : taille de la colonne id de la table commande
            string id = Guid.NewGuid().ToString("N").Substring(0, 5);
            txbCommandeNumero.Text = id;
            cbxCommandeSuiviEdit.SelectedValue = "1";
        }

        private void btnEnregistrerCommande_Click(object sender, EventArgs e)
        {
            string id = txbCommandeNumero.Text;
            DateTime dateComm= dateCommande.Value;
            double montant = Convert.ToDouble(numCommandeMontant.Text);
            int nbExemplaires = Convert.ToInt32(numCommandeExemplaires.Text);
            string idLivreDvd = txbCommandeLivreNumero.Text;
            string idSuivi = cbxCommandeSuiviEdit.SelectedValue.ToString();

            CommandeDocument commande = new CommandeDocument(
                id,
                idLivreDvd,
                idSuivi,
                "",
                nbExemplaires,
                dateComm,
                montant
            );

            bool ok = false;

            if (modeAjoutCommande)
            {
                ok = controller.CreerCommandeLivre(commande);
            } 
            else
            {
                ok = controller.ModifierSuiviCommande(id, idSuivi);
            }

            if (ok)
            {
                List<CommandeDocument> allCommandes = controller.GetAllCommandes();
                lesCommandes = allCommandes.Where(c => lesLivres.Any(l => l.Id.Equals(c.IdLivreDvd))).ToList();
                RemplirCommandesListeComplete();
                ActiverModificationCommande(false, null);
            }
            else
            {
                MessageBox.Show("Erreur lors de l'enregistrement");
            }
        }

        private void btnModifierCommande_Click(object sender, EventArgs e)
        {
            if (dgvCommandesListe.SelectedRows.Count > 0)
            {
                modeAjoutCommande = false;
                this.grpCommandeInfos.Text = "Modifier une commande";
                CommandeDocument commande = (CommandeDocument)bdgCommandeListe.List[bdgCommandeListe.Position];
                AfficheCommandeInfos(commande);
                ActiverModificationCommande(true, commande);
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.");
            }
        }

        private void btnSupprimerCommande_Click(object sender, EventArgs e)
        {
            if (dgvCommandesListe.SelectedRows.Count > 0)
            {
                CommandeDocument commande = (CommandeDocument)bdgCommandeListe.List[bdgCommandeListe.Position];
                if (MessageBox.Show("Voulez-vous vraiment supprimer la commande " + commande.Id + " ?", "Confirmation de suppression", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = controller.SupprimerCommande(commande);
                    if (ok)
                    {
                        List<CommandeDocument> allCommandes = controller.GetAllCommandes();
                        lesCommandes = allCommandes.Where(c => lesLivres.Any(l => l.Id.Equals(c.IdLivreDvd))).ToList();
                        RemplirCommandesListeComplete();
                        MessageBox.Show("Commande supprimée");
                    }
                    else
                    {
                        MessageBox.Show("Impossible de supprimer la commande. Vérifiez que la commande n'est pas encore livrée.");
                    }
                }
            }
            else
            {
                MessageBox.Show("Une ligne doit être sélectionnée.");
            }
        }
    }
}
