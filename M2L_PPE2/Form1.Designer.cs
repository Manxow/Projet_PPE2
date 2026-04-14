namespace M2L_PPE2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            // 1. Instanciation des contrôles
            menuStrip1 = new MenuStrip();
            mnuLigues = new ToolStripMenuItem();
            mnuBureaux = new ToolStripMenuItem();
            mnuEquipements = new ToolStripMenuItem();
            mnuUtilisateurs = new ToolStripMenuItem();
            mnuOutils = new ToolStripMenuItem();
            mnuOutilsTestConnexion = new ToolStripMenuItem();
            mnuOutilsSeparateur = new ToolStripSeparator();
            mnuOutilsQuitter = new ToolStripMenuItem();
            tlpMain = new TableLayoutPanel();
            pnlHeader = new Panel();
            lblTitre = new Label();
            lblSousTitre = new Label();
            grpDashboard = new GroupBox();
            tlpStats = new TableLayoutPanel();
            lblEnAttente = new Label();
            lblConformes = new Label();
            lblNonConformes = new Label();
            lblHorsService = new Label();
            lblTotalEquipements = new Label();
            lblTauxConformite = new Label();
            lblContexte = new Label();
            statusStrip1 = new StatusStrip();
            sslUtilisateur = new ToolStripStatusLabel();
            sslEspace = new ToolStripStatusLabel();
            sslConnexion = new ToolStripStatusLabel();

            // 2. Suspension des layouts
            menuStrip1.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlHeader.SuspendLayout();
            grpDashboard.SuspendLayout();
            tlpStats.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // 3. Configuration des contrôles

            // menuStrip1 — un onglet par métier + Outils
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuLigues, mnuBureaux, mnuEquipements, mnuUtilisateurs, mnuOutils });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(680, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            // mnuLigues — accès direct à la gestion des ligues
            mnuLigues.Name = "mnuLigues";
            mnuLigues.Size = new Size(50, 20);
            mnuLigues.Text = "Ligues";
            mnuLigues.Click += mnuLigues_Click;

            // mnuBureaux — accès direct à la gestion des bureaux
            mnuBureaux.Name = "mnuBureaux";
            mnuBureaux.Size = new Size(60, 20);
            mnuBureaux.Text = "Bureaux";
            mnuBureaux.Click += mnuBureaux_Click;

            // mnuEquipements — accès direct à la gestion des équipements
            mnuEquipements.Name = "mnuEquipements";
            mnuEquipements.Size = new Size(90, 20);
            mnuEquipements.Text = "Équipements";
            mnuEquipements.Click += mnuEquipements_Click;

            // mnuUtilisateurs — accès direct (admin uniquement)
            mnuUtilisateurs.Name = "mnuUtilisateurs";
            mnuUtilisateurs.Size = new Size(90, 20);
            mnuUtilisateurs.Text = "Utilisateurs";
            mnuUtilisateurs.Click += mnuUtilisateurs_Click;

            // mnuOutils — sous-menu technique
            mnuOutils.DropDownItems.AddRange(new ToolStripItem[] { mnuOutilsTestConnexion, mnuOutilsSeparateur, mnuOutilsQuitter });
            mnuOutils.Name = "mnuOutils";
            mnuOutils.Size = new Size(50, 20);
            mnuOutils.Text = "Outils";

            // mnuOutilsTestConnexion
            mnuOutilsTestConnexion.Name = "mnuOutilsTestConnexion";
            mnuOutilsTestConnexion.Size = new Size(210, 22);
            mnuOutilsTestConnexion.Text = "Tester connexion MySQL";
            mnuOutilsTestConnexion.Click += mnuOutilsTestConnexion_Click;

            // mnuOutilsSeparateur
            mnuOutilsSeparateur.Name = "mnuOutilsSeparateur";
            mnuOutilsSeparateur.Size = new Size(207, 6);

            // mnuOutilsQuitter
            mnuOutilsQuitter.Name = "mnuOutilsQuitter";
            mnuOutilsQuitter.Size = new Size(210, 22);
            mnuOutilsQuitter.Text = "Quitter";
            mnuOutilsQuitter.Click += mnuGestionQuitter_Click;

            // pnlHeader — bandeau en haut avec titre et sous-titre
            pnlHeader.BackColor = Color.SteelBlue;
            pnlHeader.Controls.Add(lblSousTitre);
            pnlHeader.Controls.Add(lblTitre);
            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.Name = "pnlHeader";

            // lblTitre
            lblTitre.AutoSize = true;
            lblTitre.BackColor = Color.Transparent;
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitre.ForeColor = Color.White;
            lblTitre.Location = new Point(16, 10);
            lblTitre.Name = "lblTitre";
            lblTitre.Text = "M2L Intégration";

            // lblSousTitre
            lblSousTitre.AutoSize = true;
            lblSousTitre.BackColor = Color.Transparent;
            lblSousTitre.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSousTitre.ForeColor = Color.WhiteSmoke;
            lblSousTitre.Location = new Point(18, 44);
            lblSousTitre.Name = "lblSousTitre";
            lblSousTitre.Text = "Maison des Ligues de Lorraine — Gestion du parc informatique";

            // tlpMain — 1 colonne, 2 lignes : bandeau + tableau de bord
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(pnlHeader, 0, 0);
            tlpMain.Controls.Add(grpDashboard, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 24);
            tlpMain.Name = "tlpMain";
            tlpMain.TabIndex = 1;

            // grpDashboard — occupe toute la largeur
            grpDashboard.Controls.Add(tlpStats);
            grpDashboard.Dock = DockStyle.Fill;
            grpDashboard.Margin = new Padding(8, 8, 8, 8);
            grpDashboard.Name = "grpDashboard";
            grpDashboard.Padding = new Padding(10, 8, 10, 8);
            grpDashboard.TabIndex = 0;
            grpDashboard.TabStop = false;
            grpDashboard.Text = "Tableau de bord — Parc informatique";

            // tlpStats — 3 colonnes x 3 lignes : 6 tuiles + 1 ligne de contexte
            tlpStats.ColumnCount = 3;
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpStats.RowCount = 3;
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tlpStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpStats.Controls.Add(lblEnAttente, 0, 0);
            tlpStats.Controls.Add(lblConformes, 1, 0);
            tlpStats.Controls.Add(lblNonConformes, 2, 0);
            tlpStats.Controls.Add(lblHorsService, 0, 1);
            tlpStats.Controls.Add(lblTotalEquipements, 1, 1);
            tlpStats.Controls.Add(lblTauxConformite, 2, 1);
            tlpStats.Controls.Add(lblContexte, 0, 2);
            tlpStats.SetColumnSpan(lblContexte, 3);
            tlpStats.Dock = DockStyle.Fill;
            tlpStats.Name = "tlpStats";
            tlpStats.TabIndex = 0;

            // Tuile : équipements en attente d'intégration (reçus, non encore traités)
            lblEnAttente.BackColor = Color.LightYellow;
            lblEnAttente.Dock = DockStyle.Fill;
            lblEnAttente.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEnAttente.ForeColor = Color.DarkOrange;
            lblEnAttente.Margin = new Padding(6, 6, 6, 6);
            lblEnAttente.Name = "lblEnAttente";
            lblEnAttente.Text = "En attente d'intégration" + "\r\n" + "?";
            lblEnAttente.TextAlign = ContentAlignment.MiddleCenter;

            // Tuile : équipements ayant passé toutes les étapes d'intégration
            lblConformes.BackColor = Color.Honeydew;
            lblConformes.Dock = DockStyle.Fill;
            lblConformes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblConformes.ForeColor = Color.DarkGreen;
            lblConformes.Margin = new Padding(6, 6, 6, 6);
            lblConformes.Name = "lblConformes";
            lblConformes.Text = "Intégrés et conformes" + "\r\n" + "?";
            lblConformes.TextAlign = ContentAlignment.MiddleCenter;

            // Tuile : équipements dont l'intégration est incomplète
            lblNonConformes.BackColor = Color.MistyRose;
            lblNonConformes.Dock = DockStyle.Fill;
            lblNonConformes.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblNonConformes.ForeColor = Color.DarkRed;
            lblNonConformes.Margin = new Padding(6, 6, 6, 6);
            lblNonConformes.Name = "lblNonConformes";
            lblNonConformes.Text = "Intégration incomplète" + "\r\n" + "?";
            lblNonConformes.TextAlign = ContentAlignment.MiddleCenter;

            // Tuile : équipements retirés du parc
            lblHorsService.BackColor = Color.WhiteSmoke;
            lblHorsService.Dock = DockStyle.Fill;
            lblHorsService.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHorsService.ForeColor = Color.DimGray;
            lblHorsService.Margin = new Padding(6, 6, 6, 6);
            lblHorsService.Name = "lblHorsService";
            lblHorsService.Text = "Hors service" + "\r\n" + "?";
            lblHorsService.TextAlign = ContentAlignment.MiddleCenter;

            // Tuile : total du parc informatique géré
            lblTotalEquipements.BackColor = Color.AliceBlue;
            lblTotalEquipements.Dock = DockStyle.Fill;
            lblTotalEquipements.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalEquipements.ForeColor = Color.SteelBlue;
            lblTotalEquipements.Margin = new Padding(6, 6, 6, 6);
            lblTotalEquipements.Name = "lblTotalEquipements";
            lblTotalEquipements.Text = "Total du parc" + "\r\n" + "?";
            lblTotalEquipements.TextAlign = ContentAlignment.MiddleCenter;

            // Tuile : taux de conformité (couleur mise à jour dynamiquement selon le seuil)
            lblTauxConformite.BackColor = Color.AliceBlue;
            lblTauxConformite.Dock = DockStyle.Fill;
            lblTauxConformite.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTauxConformite.ForeColor = Color.SteelBlue;
            lblTauxConformite.Margin = new Padding(6, 6, 6, 6);
            lblTauxConformite.Name = "lblTauxConformite";
            lblTauxConformite.Text = "Taux de conformité" + "\r\n" + "?";
            lblTauxConformite.TextAlign = ContentAlignment.MiddleCenter;

            // lblContexte — ligues et bureaux hébergés
            lblContexte.AutoSize = false;
            lblContexte.Dock = DockStyle.Fill;
            lblContexte.Font = new Font("Segoe UI", 9F);
            lblContexte.ForeColor = Color.DimGray;
            lblContexte.Margin = new Padding(6, 12, 6, 4);
            lblContexte.Name = "lblContexte";
            lblContexte.Text = "Ligues hébergées : ?   |   Bureaux : ?";
            lblContexte.TextAlign = ContentAlignment.TopLeft;

            // statusStrip1 — barre d'état en bas
            statusStrip1.Items.AddRange(new ToolStripItem[] { sslUtilisateur, sslEspace, sslConnexion });
            statusStrip1.Location = new Point(0, 470);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(680, 22);
            statusStrip1.TabIndex = 2;

            sslUtilisateur.Name = "sslUtilisateur";
            sslUtilisateur.Size = new Size(150, 17);
            sslUtilisateur.Text = "Utilisateur : ?";
            sslUtilisateur.TextAlign = ContentAlignment.MiddleLeft;

            sslEspace.Name = "sslEspace";
            sslEspace.Size = new Size(400, 17);
            sslEspace.Spring = true;
            sslEspace.Text = string.Empty;

            sslConnexion.Name = "sslConnexion";
            sslConnexion.Size = new Size(180, 17);
            sslConnexion.Text = "Base de données : ?";

            // 5. Configuration du formulaire (en dernier)
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(680, 492);
            Controls.Add(tlpMain);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(560, 420);
            Name = "Form1";
            Text = "M2L Intégration";

            // 6. Reprise des layouts
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tlpMain.ResumeLayout(false);
            grpDashboard.ResumeLayout(false);
            tlpStats.ResumeLayout(false);
            tlpStats.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // 7. Champs de contrôles
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuLigues;
        private ToolStripMenuItem mnuBureaux;
        private ToolStripMenuItem mnuEquipements;
        private ToolStripMenuItem mnuUtilisateurs;
        private ToolStripMenuItem mnuOutils;
        private ToolStripMenuItem mnuOutilsTestConnexion;
        private ToolStripSeparator mnuOutilsSeparateur;
        private ToolStripMenuItem mnuOutilsQuitter;
        private TableLayoutPanel tlpMain;
        private Panel pnlHeader;
        private Label lblTitre;
        private Label lblSousTitre;
        private GroupBox grpDashboard;
        private TableLayoutPanel tlpStats;
        private Label lblEnAttente;
        private Label lblConformes;
        private Label lblNonConformes;
        private Label lblHorsService;
        private Label lblTotalEquipements;
        private Label lblTauxConformite;
        private Label lblContexte;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel sslUtilisateur;
        private ToolStripStatusLabel sslEspace;
        private ToolStripStatusLabel sslConnexion;
    }
}
