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
    public partial class FrmAuthentification : Form
    {
        private FrmMediatekController controller;

        /// <summary>
        /// Utilisateur authentifié (null si non connecté).
        /// </summary>
        public Utilisateur UtilisateurConnecte { get; private set; } = null;

        public FrmAuthentification()
        {
            InitializeComponent();
            Init();
        }

        private void Init()
        {
            controller = new FrmMediatekController();
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            String login = txtLogin.Text.Trim();
            String pwd = txtPwd.Text;
            if (String.IsNullOrEmpty(login) || String.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("Tous les champs doivent être remplis.", "Information");
            }
            else
            {
                Utilisateur utilisateur = controller.ControlerAuthentification(login, pwd);
                if (utilisateur == null)
                {
                    MessageBox.Show("Identifiants incorrects. Veuillez réessayer.", "Authentification échouée",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPwd.Clear();
                    return;
                }
                if (utilisateur.Service.Equals("Culture", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        "Bonjour " + utilisateur.Login + ".\n\n" +
                        "Vous appartenez au service Culture.\n" +
                        "Vous n'avez pas les droits suffisants pour accéder à cette application.",
                        "Accès refusé",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop);
                    Application.Exit();
                    return;
                }

                UtilisateurConnecte = utilisateur;
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
        }
    }
}
