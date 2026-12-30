using MediaTekDocuments.controller;
using MediaTekDocuments.model;
using System;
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
    public partial class FrmCommandeRevue : Form
    {

        private readonly FrmMediatekController controller;
        private readonly BindingSource bdgCommandeListe = new BindingSource();
        private List<Abonnement> lesAbonnements = new List<Abonnement>();
        public List<Revue> lesRevues = new List<Revue>();
        private bool modeAjoutCommande = false;

        public FrmCommandeRevue()
        {
            InitializeComponent();
            this.controller = new FrmMediatekController();
            lesAbonnements = controller.GetAllAbonnements();
            RemplirCommandesListeComplete();
            ActiverModificationCommande(false, null);
        }

        /// <summary>
        /// Affichage de la liste complète des commandes
        /// et annulation de toutes les recherches et filtres
        /// </summary>
        private void RemplirCommandesListeComplete()
        {
            RemplirCommandesListe(lesAbonnements);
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
        private void RemplirCommandesListe(List<Abonnement> commandes)
        {
            bdgCommandeListe.DataSource = commandes;
            dgvCommandesListe.DataSource = bdgCommandeListe;
            dgvCommandesListe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvCommandesListe.Columns["id"].DisplayIndex = 0;
            dgvCommandesListe.Columns["idRevue"].HeaderText = "N° revue";
            dgvCommandesListe.Columns["dateCommande"].HeaderText = "Date commande";
            dgvCommandesListe.Columns["dateFinAbonnement"].HeaderText = "Date fin abonnement";
        }


        /// <summary>
        /// Vide les zones d'affichage des informations de la commande
        /// </summary>
        private void VideCommandeInfos()
        {
            txbCommandeNumero.Text = "";
            txbCommandeDate.Text = "";
            txbCommandeMontant.Text = "";
            txbFinAbonnement.Text = "";
            txbCommandeRevueNumero.Text = "";
        }

        /// <summary>
        /// Activer les modifications de la commande sélectionnée
        /// </summary>
        /// <param name="modifEnCours">modification en cours</param>
        private void ActiverModificationCommande(bool modifEnCours, Abonnement commande)
        {
            txbCommandeNumero.Enabled = false;
            txbCommandeDate.ReadOnly = !modifEnCours;
            txbCommandeMontant.ReadOnly = !modifEnCours;
            txbFinAbonnement.ReadOnly = !modifEnCours;
            txbCommandeRevueNumero.ReadOnly = !modifEnCours;
            btnEnregistrerCommande.Visible = modifEnCours;
            btnAnnulerCommande.Visible = modifEnCours;
            dateCommande.Visible = modifEnCours;
            dateFinAbonnement.Visible = modifEnCours;
            numCommandeMontant.Visible = modifEnCours;
            txbCommandeDate.Visible = !modifEnCours;
            txbCommandeMontant.Visible = !modifEnCours;
            txbFinAbonnement.Visible = !modifEnCours;
            if (commande != null)
            {
                dateCommande.Value = commande.DateCommande;
                dateFinAbonnement.Value = commande.DateFinAbonnement;
                numCommandeMontant.Value = (decimal)commande.Montant;
                dateCommande.Enabled = false;
                numCommandeMontant.Enabled = false;
                dateFinAbonnement.Enabled = false;
                txbCommandeRevueNumero.Enabled = false;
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
                    Abonnement cmd = (Abonnement)bdgCommandeListe.List[bdgCommandeListe.Position];
                    AfficheCommandeInfos(cmd);
                    Revue revue = lesRevues.Find(x => x.Id.Equals(cmd.IdRevue));
                    if (revue != null)
                    {
                        AfficheRevuesInfos(revue);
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

            List<Abonnement> sorted = new List<Abonnement>();

            switch (col)
            {
                case "Id":
                    sorted = lesAbonnements.OrderBy(c => c.Id).ToList();
                    break;
                case "N° revue":
                    sorted = lesAbonnements.OrderBy(c => c.IdRevue).ToList();
                    break;
                case "Date commande":
                    sorted = lesAbonnements.OrderByDescending(c => c.DateCommande).ToList();
                    break;
                case "Montant":
                    sorted = lesAbonnements.OrderBy(c => c.Montant).ToList();
                    break;
                case "Date fin abonnement":
                    sorted = lesAbonnements.OrderByDescending(c => c.DateFinAbonnement).ToList();
                    break;
            }

            RemplirCommandesListe(sorted);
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
        }

        private void AfficheCommandeInfos(Abonnement cmd)
        {
            txbCommandeNumero.Text = cmd.Id;
            txbCommandeDate.Text = cmd.DateCommande.ToString("dd/MM/yyyy");
            txbCommandeMontant.Text = cmd.Montant.ToString();
            txbFinAbonnement.Text = cmd.DateFinAbonnement.ToString("dd/MM/yyyy");
            txbCommandeRevueNumero.Text = cmd.IdRevue;
        }


        /// <summary>
        /// Recherche et affichage de la revue dont on a saisi le numéro.
        /// Si non trouvé, affichage d'un MessageBox.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnRevuesNumRecherche_Click(object sender, EventArgs e)
        {
            if (!txbRevueNumRecherche.Text.Equals(""))
            {
                Abonnement commande = lesAbonnements.Find(x => x.IdRevue.Equals(txbRevueNumRecherche.Text));
                if (commande != null)
                {
                    List<Abonnement> commandes = new List<Abonnement>() { commande };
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
        }

        private void btnEnregistrerCommande_Click(object sender, EventArgs e)
        {
            string id = txbCommandeNumero.Text;
            DateTime dateComm = dateCommande.Value;
            double montant = Convert.ToDouble(numCommandeMontant.Text);
            DateTime dateFinAbo = dateFinAbonnement.Value;
            string idRevue = txbCommandeRevueNumero.Text;

            Abonnement commande = new Abonnement(
                id,
                idRevue,
                dateFinAbo,
                dateComm,
                montant
            );

            bool ok = false;

            if (modeAjoutCommande)
            {
                ok = controller.CreerCommandeRevue(commande);
            }
            /*else
            {
                ok = controller.ModifierSuiviCommande(id, idSuivi);
            }*/

            if (ok)
            {
                lesAbonnements = controller.GetAllAbonnements();
                RemplirCommandesListeComplete();
                ActiverModificationCommande(false, null);
            }
            else
            {
                MessageBox.Show("Erreur lors de l'enregistrement");
            }
        }

        private void btnSupprimerCommande_Click(object sender, EventArgs e)
        {
            if (dgvCommandesListe.SelectedRows.Count > 0)
            {
                Abonnement commande = (Abonnement)bdgCommandeListe.List[bdgCommandeListe.Position];
                if (MessageBox.Show("Voulez-vous vraiment supprimer la commande " + commande.Id + " ?", "Confirmation de suppression", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    bool ok = controller.SupprimerAbonnement(commande);
                    if (ok)
                    {
                        lesAbonnements = controller.GetAllAbonnements();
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
