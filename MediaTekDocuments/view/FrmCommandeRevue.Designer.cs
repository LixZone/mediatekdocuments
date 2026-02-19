namespace MediaTekDocuments.view
{
    partial class FrmCommandeRevue
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpCommandesRecherche = new System.Windows.Forms.GroupBox();
            this.grpRevuesInfos = new System.Windows.Forms.GroupBox();
            this.txbRevuesImage = new System.Windows.Forms.TextBox();
            this.txbRevuesRayon = new System.Windows.Forms.TextBox();
            this.txbRevuesPublic = new System.Windows.Forms.TextBox();
            this.txbRevuesGenre = new System.Windows.Forms.TextBox();
            this.txbRevuesDateMiseADispo = new System.Windows.Forms.TextBox();
            this.txbRevuesPeriodicite = new System.Windows.Forms.TextBox();
            this.txbRevuesTitre = new System.Windows.Forms.TextBox();
            this.txbRevuesNumero = new System.Windows.Forms.TextBox();
            this.label35 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.label45 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.label47 = new System.Windows.Forms.Label();
            this.btnAjoutCommande = new System.Windows.Forms.Button();
            this.btnRevueNumRecherche = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txbRevueNumRecherche = new System.Windows.Forms.TextBox();
            this.dgvCommandesListe = new System.Windows.Forms.DataGridView();
            this.grpCommandeInfos = new System.Windows.Forms.GroupBox();
            this.dateFinAbonnement = new System.Windows.Forms.DateTimePicker();
            this.txbCommandeRevueNumero = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.numCommandeMontant = new System.Windows.Forms.NumericUpDown();
            this.dateCommande = new System.Windows.Forms.DateTimePicker();
            this.btnAnnulerCommande = new System.Windows.Forms.Button();
            this.btnEnregistrerCommande = new System.Windows.Forms.Button();
            this.txbFinAbonnement = new System.Windows.Forms.TextBox();
            this.txbCommandeMontant = new System.Windows.Forms.TextBox();
            this.txbCommandeDate = new System.Windows.Forms.TextBox();
            this.txbCommandeNumero = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnSupprimerCommande = new System.Windows.Forms.Button();
            this.grpCommandesRecherche.SuspendLayout();
            this.grpRevuesInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandesListe)).BeginInit();
            this.grpCommandeInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCommandeMontant)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCommandesRecherche
            // 
            this.grpCommandesRecherche.Controls.Add(this.grpRevuesInfos);
            this.grpCommandesRecherche.Controls.Add(this.btnSupprimerCommande);
            this.grpCommandesRecherche.Controls.Add(this.btnAjoutCommande);
            this.grpCommandesRecherche.Controls.Add(this.btnRevueNumRecherche);
            this.grpCommandesRecherche.Controls.Add(this.label5);
            this.grpCommandesRecherche.Controls.Add(this.txbRevueNumRecherche);
            this.grpCommandesRecherche.Controls.Add(this.dgvCommandesListe);
            this.grpCommandesRecherche.Location = new System.Drawing.Point(12, 12);
            this.grpCommandesRecherche.Name = "grpCommandesRecherche";
            this.grpCommandesRecherche.Size = new System.Drawing.Size(1426, 340);
            this.grpCommandesRecherche.TabIndex = 21;
            this.grpCommandesRecherche.TabStop = false;
            this.grpCommandesRecherche.Text = "Recherches";
            // 
            // grpRevuesInfos
            // 
            this.grpRevuesInfos.Controls.Add(this.txbRevuesImage);
            this.grpRevuesInfos.Controls.Add(this.txbRevuesRayon);
            this.grpRevuesInfos.Controls.Add(this.txbRevuesPublic);
            this.grpRevuesInfos.Controls.Add(this.txbRevuesGenre);
            this.grpRevuesInfos.Controls.Add(this.txbRevuesDateMiseADispo);
            this.grpRevuesInfos.Controls.Add(this.txbRevuesPeriodicite);
            this.grpRevuesInfos.Controls.Add(this.txbRevuesTitre);
            this.grpRevuesInfos.Controls.Add(this.txbRevuesNumero);
            this.grpRevuesInfos.Controls.Add(this.label35);
            this.grpRevuesInfos.Controls.Add(this.label36);
            this.grpRevuesInfos.Controls.Add(this.label37);
            this.grpRevuesInfos.Controls.Add(this.label43);
            this.grpRevuesInfos.Controls.Add(this.label44);
            this.grpRevuesInfos.Controls.Add(this.label45);
            this.grpRevuesInfos.Controls.Add(this.label46);
            this.grpRevuesInfos.Controls.Add(this.label47);
            this.grpRevuesInfos.Location = new System.Drawing.Point(859, 63);
            this.grpRevuesInfos.Name = "grpRevuesInfos";
            this.grpRevuesInfos.Size = new System.Drawing.Size(553, 235);
            this.grpRevuesInfos.TabIndex = 23;
            this.grpRevuesInfos.TabStop = false;
            this.grpRevuesInfos.Text = "Informations détaillées";
            // 
            // txbRevuesImage
            // 
            this.txbRevuesImage.Location = new System.Drawing.Point(150, 195);
            this.txbRevuesImage.Name = "txbRevuesImage";
            this.txbRevuesImage.ReadOnly = true;
            this.txbRevuesImage.Size = new System.Drawing.Size(391, 20);
            this.txbRevuesImage.TabIndex = 31;
            // 
            // txbRevuesRayon
            // 
            this.txbRevuesRayon.Location = new System.Drawing.Point(150, 170);
            this.txbRevuesRayon.Name = "txbRevuesRayon";
            this.txbRevuesRayon.ReadOnly = true;
            this.txbRevuesRayon.Size = new System.Drawing.Size(207, 20);
            this.txbRevuesRayon.TabIndex = 30;
            // 
            // txbRevuesPublic
            // 
            this.txbRevuesPublic.Location = new System.Drawing.Point(150, 145);
            this.txbRevuesPublic.Name = "txbRevuesPublic";
            this.txbRevuesPublic.ReadOnly = true;
            this.txbRevuesPublic.Size = new System.Drawing.Size(207, 20);
            this.txbRevuesPublic.TabIndex = 29;
            // 
            // txbRevuesGenre
            // 
            this.txbRevuesGenre.Location = new System.Drawing.Point(150, 120);
            this.txbRevuesGenre.Name = "txbRevuesGenre";
            this.txbRevuesGenre.ReadOnly = true;
            this.txbRevuesGenre.Size = new System.Drawing.Size(207, 20);
            this.txbRevuesGenre.TabIndex = 28;
            // 
            // txbRevuesDateMiseADispo
            // 
            this.txbRevuesDateMiseADispo.Location = new System.Drawing.Point(150, 95);
            this.txbRevuesDateMiseADispo.Name = "txbRevuesDateMiseADispo";
            this.txbRevuesDateMiseADispo.ReadOnly = true;
            this.txbRevuesDateMiseADispo.Size = new System.Drawing.Size(100, 20);
            this.txbRevuesDateMiseADispo.TabIndex = 27;
            // 
            // txbRevuesPeriodicite
            // 
            this.txbRevuesPeriodicite.Location = new System.Drawing.Point(150, 70);
            this.txbRevuesPeriodicite.Name = "txbRevuesPeriodicite";
            this.txbRevuesPeriodicite.ReadOnly = true;
            this.txbRevuesPeriodicite.Size = new System.Drawing.Size(100, 20);
            this.txbRevuesPeriodicite.TabIndex = 26;
            // 
            // txbRevuesTitre
            // 
            this.txbRevuesTitre.Location = new System.Drawing.Point(150, 45);
            this.txbRevuesTitre.Name = "txbRevuesTitre";
            this.txbRevuesTitre.ReadOnly = true;
            this.txbRevuesTitre.Size = new System.Drawing.Size(391, 20);
            this.txbRevuesTitre.TabIndex = 25;
            // 
            // txbRevuesNumero
            // 
            this.txbRevuesNumero.Location = new System.Drawing.Point(150, 20);
            this.txbRevuesNumero.Name = "txbRevuesNumero";
            this.txbRevuesNumero.ReadOnly = true;
            this.txbRevuesNumero.Size = new System.Drawing.Size(100, 20);
            this.txbRevuesNumero.TabIndex = 24;
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.Location = new System.Drawing.Point(6, 120);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(49, 13);
            this.label35.TabIndex = 22;
            this.label35.Text = "Genre :";
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label36.Location = new System.Drawing.Point(6, 145);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(50, 13);
            this.label36.TabIndex = 19;
            this.label36.Text = "Public :";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label37.Location = new System.Drawing.Point(6, 170);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(51, 13);
            this.label37.TabIndex = 17;
            this.label37.Text = "Rayon :";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.Location = new System.Drawing.Point(6, 45);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(41, 13);
            this.label43.TabIndex = 8;
            this.label43.Text = "Titre :";
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.Location = new System.Drawing.Point(6, 20);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(135, 13);
            this.label44.TabIndex = 5;
            this.label44.Text = "Numéro de document :";
            // 
            // label45
            // 
            this.label45.AutoSize = true;
            this.label45.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label45.Location = new System.Drawing.Point(6, 70);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(75, 13);
            this.label45.TabIndex = 9;
            this.label45.Text = "Périodicité :";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label46.Location = new System.Drawing.Point(6, 195);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(117, 13);
            this.label46.TabIndex = 6;
            this.label46.Text = "Chemin de l\'image :";
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label47.Location = new System.Drawing.Point(6, 95);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(118, 13);
            this.label47.TabIndex = 10;
            this.label47.Text = "Délai mise à dispo :";
            // 
            // btnAjoutCommande
            // 
            this.btnAjoutCommande.Location = new System.Drawing.Point(9, 304);
            this.btnAjoutCommande.Name = "btnAjoutCommande";
            this.btnAjoutCommande.Size = new System.Drawing.Size(75, 23);
            this.btnAjoutCommande.TabIndex = 20;
            this.btnAjoutCommande.Text = "Ajouter";
            this.btnAjoutCommande.UseVisualStyleBackColor = true;
            this.btnAjoutCommande.Click += new System.EventHandler(this.btnAjoutCommande_Click);
            // 
            // btnRevueNumRecherche
            // 
            this.btnRevueNumRecherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRevueNumRecherche.Location = new System.Drawing.Point(340, 23);
            this.btnRevueNumRecherche.Name = "btnRevueNumRecherche";
            this.btnRevueNumRecherche.Size = new System.Drawing.Size(96, 22);
            this.btnRevueNumRecherche.TabIndex = 14;
            this.btnRevueNumRecherche.Text = "Rechercher";
            this.btnRevueNumRecherche.UseVisualStyleBackColor = true;
            this.btnRevueNumRecherche.Click += new System.EventHandler(this.BtnRevuesNumRecherche_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(248, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Saisir un numéro de la revue commandée :";
            // 
            // txbRevueNumRecherche
            // 
            this.txbRevueNumRecherche.Location = new System.Drawing.Point(257, 24);
            this.txbRevueNumRecherche.Name = "txbRevueNumRecherche";
            this.txbRevueNumRecherche.Size = new System.Drawing.Size(67, 20);
            this.txbRevueNumRecherche.TabIndex = 12;
            // 
            // dgvCommandesListe
            // 
            this.dgvCommandesListe.AllowUserToAddRows = false;
            this.dgvCommandesListe.AllowUserToDeleteRows = false;
            this.dgvCommandesListe.AllowUserToResizeColumns = false;
            this.dgvCommandesListe.AllowUserToResizeRows = false;
            this.dgvCommandesListe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCommandesListe.Location = new System.Drawing.Point(9, 63);
            this.dgvCommandesListe.MultiSelect = false;
            this.dgvCommandesListe.Name = "dgvCommandesListe";
            this.dgvCommandesListe.ReadOnly = true;
            this.dgvCommandesListe.RowHeadersVisible = false;
            this.dgvCommandesListe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCommandesListe.Size = new System.Drawing.Size(844, 235);
            this.dgvCommandesListe.TabIndex = 4;
            this.dgvCommandesListe.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DgvCommandesListe_ColumnHeaderMouseClick);
            this.dgvCommandesListe.SelectionChanged += new System.EventHandler(this.DgvCommandesListe_SelectionChanged);
            // 
            // grpCommandeInfos
            // 
            this.grpCommandeInfos.Controls.Add(this.dateFinAbonnement);
            this.grpCommandeInfos.Controls.Add(this.txbCommandeRevueNumero);
            this.grpCommandeInfos.Controls.Add(this.label1);
            this.grpCommandeInfos.Controls.Add(this.numCommandeMontant);
            this.grpCommandeInfos.Controls.Add(this.dateCommande);
            this.grpCommandeInfos.Controls.Add(this.btnAnnulerCommande);
            this.grpCommandeInfos.Controls.Add(this.btnEnregistrerCommande);
            this.grpCommandeInfos.Controls.Add(this.txbFinAbonnement);
            this.grpCommandeInfos.Controls.Add(this.txbCommandeMontant);
            this.grpCommandeInfos.Controls.Add(this.txbCommandeDate);
            this.grpCommandeInfos.Controls.Add(this.txbCommandeNumero);
            this.grpCommandeInfos.Controls.Add(this.label22);
            this.grpCommandeInfos.Controls.Add(this.label10);
            this.grpCommandeInfos.Controls.Add(this.label7);
            this.grpCommandeInfos.Controls.Add(this.label11);
            this.grpCommandeInfos.Location = new System.Drawing.Point(12, 358);
            this.grpCommandeInfos.Name = "grpCommandeInfos";
            this.grpCommandeInfos.Size = new System.Drawing.Size(853, 201);
            this.grpCommandeInfos.TabIndex = 22;
            this.grpCommandeInfos.TabStop = false;
            this.grpCommandeInfos.Text = "Informations détaillées";
            // 
            // dateFinAbonnement
            // 
            this.dateFinAbonnement.Location = new System.Drawing.Point(150, 98);
            this.dateFinAbonnement.Name = "dateFinAbonnement";
            this.dateFinAbonnement.Size = new System.Drawing.Size(200, 20);
            this.dateFinAbonnement.TabIndex = 42;
            // 
            // txbCommandeRevueNumero
            // 
            this.txbCommandeRevueNumero.Location = new System.Drawing.Point(150, 124);
            this.txbCommandeRevueNumero.Name = "txbCommandeRevueNumero";
            this.txbCommandeRevueNumero.ReadOnly = true;
            this.txbCommandeRevueNumero.Size = new System.Drawing.Size(207, 20);
            this.txbCommandeRevueNumero.TabIndex = 41;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 124);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 13);
            this.label1.TabIndex = 40;
            this.label1.Text = "Numéro de la revue :";
            // 
            // numCommandeMontant
            // 
            this.numCommandeMontant.Location = new System.Drawing.Point(150, 69);
            this.numCommandeMontant.Name = "numCommandeMontant";
            this.numCommandeMontant.Size = new System.Drawing.Size(120, 20);
            this.numCommandeMontant.TabIndex = 38;
            // 
            // dateCommande
            // 
            this.dateCommande.Location = new System.Drawing.Point(150, 46);
            this.dateCommande.Name = "dateCommande";
            this.dateCommande.Size = new System.Drawing.Size(200, 20);
            this.dateCommande.TabIndex = 37;
            // 
            // btnAnnulerCommande
            // 
            this.btnAnnulerCommande.Location = new System.Drawing.Point(90, 160);
            this.btnAnnulerCommande.Name = "btnAnnulerCommande";
            this.btnAnnulerCommande.Size = new System.Drawing.Size(75, 23);
            this.btnAnnulerCommande.TabIndex = 35;
            this.btnAnnulerCommande.Text = "Annuler";
            this.btnAnnulerCommande.UseVisualStyleBackColor = true;
            // 
            // btnEnregistrerCommande
            // 
            this.btnEnregistrerCommande.Location = new System.Drawing.Point(9, 160);
            this.btnEnregistrerCommande.Name = "btnEnregistrerCommande";
            this.btnEnregistrerCommande.Size = new System.Drawing.Size(75, 23);
            this.btnEnregistrerCommande.TabIndex = 34;
            this.btnEnregistrerCommande.Text = "Enregistrer";
            this.btnEnregistrerCommande.UseVisualStyleBackColor = true;
            this.btnEnregistrerCommande.Click += new System.EventHandler(this.btnEnregistrerCommande_Click);
            // 
            // txbFinAbonnement
            // 
            this.txbFinAbonnement.Location = new System.Drawing.Point(150, 98);
            this.txbFinAbonnement.Name = "txbFinAbonnement";
            this.txbFinAbonnement.ReadOnly = true;
            this.txbFinAbonnement.Size = new System.Drawing.Size(207, 20);
            this.txbFinAbonnement.TabIndex = 28;
            // 
            // txbCommandeMontant
            // 
            this.txbCommandeMontant.Location = new System.Drawing.Point(150, 70);
            this.txbCommandeMontant.Name = "txbCommandeMontant";
            this.txbCommandeMontant.ReadOnly = true;
            this.txbCommandeMontant.Size = new System.Drawing.Size(207, 20);
            this.txbCommandeMontant.TabIndex = 26;
            // 
            // txbCommandeDate
            // 
            this.txbCommandeDate.Location = new System.Drawing.Point(150, 45);
            this.txbCommandeDate.Name = "txbCommandeDate";
            this.txbCommandeDate.ReadOnly = true;
            this.txbCommandeDate.Size = new System.Drawing.Size(207, 20);
            this.txbCommandeDate.TabIndex = 25;
            // 
            // txbCommandeNumero
            // 
            this.txbCommandeNumero.Location = new System.Drawing.Point(150, 20);
            this.txbCommandeNumero.Name = "txbCommandeNumero";
            this.txbCommandeNumero.ReadOnly = true;
            this.txbCommandeNumero.Size = new System.Drawing.Size(100, 20);
            this.txbCommandeNumero.TabIndex = 24;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(6, 98);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(143, 13);
            this.label22.TabIndex = 22;
            this.label22.Text = "Date fin d\'abonnement :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(6, 45);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(124, 13);
            this.label10.TabIndex = 8;
            this.label10.Text = "Date de commande :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(140, 13);
            this.label7.TabIndex = 5;
            this.label7.Text = "Numéro de commande :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(6, 70);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(61, 13);
            this.label11.TabIndex = 9;
            this.label11.Text = "Montant :";
            // 
            // btnSupprimerCommande
            // 
            this.btnSupprimerCommande.Location = new System.Drawing.Point(90, 304);
            this.btnSupprimerCommande.Name = "btnSupprimerCommande";
            this.btnSupprimerCommande.Size = new System.Drawing.Size(75, 23);
            this.btnSupprimerCommande.TabIndex = 22;
            this.btnSupprimerCommande.Text = "Supprimer";
            this.btnSupprimerCommande.UseVisualStyleBackColor = true;
            this.btnSupprimerCommande.Click += new System.EventHandler(this.btnSupprimerCommande_Click);
            // 
            // FrmCommandeRevue
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1479, 592);
            this.Controls.Add(this.grpCommandeInfos);
            this.Controls.Add(this.grpCommandesRecherche);
            this.Name = "FrmCommandeRevue";
            this.Text = "FrmCommandeRevue";
            this.grpCommandesRecherche.ResumeLayout(false);
            this.grpCommandesRecherche.PerformLayout();
            this.grpRevuesInfos.ResumeLayout(false);
            this.grpRevuesInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandesListe)).EndInit();
            this.grpCommandeInfos.ResumeLayout(false);
            this.grpCommandeInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCommandeMontant)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCommandesRecherche;
        private System.Windows.Forms.Button btnAjoutCommande;
        private System.Windows.Forms.Button btnRevueNumRecherche;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txbRevueNumRecherche;
        private System.Windows.Forms.DataGridView dgvCommandesListe;
        private System.Windows.Forms.GroupBox grpCommandeInfos;
        private System.Windows.Forms.TextBox txbCommandeRevueNumero;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numCommandeMontant;
        private System.Windows.Forms.DateTimePicker dateCommande;
        private System.Windows.Forms.Button btnAnnulerCommande;
        private System.Windows.Forms.Button btnEnregistrerCommande;
        private System.Windows.Forms.TextBox txbFinAbonnement;
        private System.Windows.Forms.TextBox txbCommandeMontant;
        private System.Windows.Forms.TextBox txbCommandeDate;
        private System.Windows.Forms.TextBox txbCommandeNumero;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox grpRevuesInfos;
        private System.Windows.Forms.TextBox txbRevuesImage;
        private System.Windows.Forms.TextBox txbRevuesRayon;
        private System.Windows.Forms.TextBox txbRevuesPublic;
        private System.Windows.Forms.TextBox txbRevuesGenre;
        private System.Windows.Forms.TextBox txbRevuesDateMiseADispo;
        private System.Windows.Forms.TextBox txbRevuesPeriodicite;
        private System.Windows.Forms.TextBox txbRevuesTitre;
        private System.Windows.Forms.TextBox txbRevuesNumero;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.DateTimePicker dateFinAbonnement;
        private System.Windows.Forms.Button btnSupprimerCommande;
    }
}