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
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnTestConnexion = new Button();
            btnLigues = new Button();
            btnUtilisateurs = new Button();
            btnBureaux = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblTitre = new Label();
            lblDescription = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            grpDashboard = new GroupBox();
            tableDashboard = new TableLayoutPanel();
            lblEtatConnexion = new Label();
            lblNbLigues = new Label();
            lblNbBureaux = new Label();
            lblNbUtilisateurs = new Label();
            tipMenu = new ToolTip(components);
            menuStrip1 = new MenuStrip();
            mnuFichier = new ToolStripMenuItem();
            mnuFichierQuitter = new ToolStripMenuItem();
            mnuLigues = new ToolStripMenuItem();
            mnuBureaux = new ToolStripMenuItem();
            mnuUtilisateurs = new ToolStripMenuItem();
            mnuOutils = new ToolStripMenuItem();
            mnuOutilsTestConnexion = new ToolStripMenuItem();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            grpDashboard.SuspendLayout();
            tableDashboard.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnTestConnexion
            // 
            btnTestConnexion.AutoSize = true;
            btnTestConnexion.Location = new Point(3, 3);
            btnTestConnexion.MinimumSize = new Size(320, 44);
            btnTestConnexion.Name = "btnTestConnexion";
            btnTestConnexion.Padding = new Padding(8, 0, 8, 0);
            btnTestConnexion.Size = new Size(348, 44);
            btnTestConnexion.TabIndex = 0;
            btnTestConnexion.Text = "Tester la connexion à MySQL";
            tipMenu.SetToolTip(btnTestConnexion, "Vérifie que l'application peut se connecter à la base MySQL (WAMP). À faire en premier.");
            btnTestConnexion.UseVisualStyleBackColor = true;
            btnTestConnexion.Click += btnTestConnexion_Click;
            // 
            // btnLigues
            // 
            btnLigues.AutoSize = true;
            btnLigues.Location = new Point(3, 53);
            btnLigues.MinimumSize = new Size(320, 44);
            btnLigues.Name = "btnLigues";
            btnLigues.Padding = new Padding(8, 0, 8, 0);
            btnLigues.Size = new Size(398, 44);
            btnLigues.TabIndex = 1;
            btnLigues.Text = "Gestion des ligues (organisations)";
            tipMenu.SetToolTip(btnLigues, "Créer / modifier / supprimer les ligues hébergées. Une ligue peut occuper plusieurs bureaux.");
            btnLigues.UseVisualStyleBackColor = true;
            btnLigues.Click += btnLigues_Click;
            // 
            // btnUtilisateurs
            // 
            btnUtilisateurs.AutoSize = true;
            btnUtilisateurs.Location = new Point(3, 153);
            btnUtilisateurs.MinimumSize = new Size(320, 44);
            btnUtilisateurs.Name = "btnUtilisateurs";
            btnUtilisateurs.Padding = new Padding(8, 0, 8, 0);
            btnUtilisateurs.Size = new Size(399, 44);
            btnUtilisateurs.TabIndex = 3;
            btnUtilisateurs.Text = "Gestion des utilisateurs (comptes)";
            tipMenu.SetToolTip(btnUtilisateurs, "Gérer les comptes de l'application (Admin / Technicien). Le mot de passe est stocké hashé.");
            btnUtilisateurs.UseVisualStyleBackColor = true;
            btnUtilisateurs.Click += btnUtilisateurs_Click;
            // 
            // btnBureaux
            // 
            btnBureaux.AutoSize = true;
            btnBureaux.Location = new Point(3, 103);
            btnBureaux.MinimumSize = new Size(320, 44);
            btnBureaux.Name = "btnBureaux";
            btnBureaux.Padding = new Padding(8, 0, 8, 0);
            btnBureaux.Size = new Size(347, 44);
            btnBureaux.TabIndex = 2;
            btnBureaux.Text = "Gestion des bureaux (locaux)";
            tipMenu.SetToolTip(btnBureaux, "Créer / modifier / supprimer les bureaux et les rattacher à une ligue.");
            btnBureaux.UseVisualStyleBackColor = true;
            btnBureaux.Click += btnBureaux_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(lblTitre, 0, 0);
            tableLayoutPanel1.Controls.Add(lblDescription, 0, 1);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 3);
            tableLayoutPanel1.Controls.Add(grpDashboard, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 40);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(16);
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(840, 654);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblTitre, 2);
            lblTitre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitre.Location = new Point(19, 16);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(311, 51);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "M2L Intégration";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblDescription, 2);
            lblDescription.Location = new Point(19, 606);
            lblDescription.Margin = new Padding(3, 8, 3, 12);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(793, 1);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Utilisez le menu en haut (Gestion / Outils). Une ligue = une organisation hébergée. Créez d'abord les ligues, puis les bureaux.";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnTestConnexion);
            flowLayoutPanel1.Controls.Add(btnLigues);
            flowLayoutPanel1.Controls.Add(btnBureaux);
            flowLayoutPanel1.Controls.Add(btnUtilisateurs);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(19, 621);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(354, 14);
            flowLayoutPanel1.TabIndex = 2;
            flowLayoutPanel1.Visible = false;
            flowLayoutPanel1.WrapContents = false;
            // 
            // grpDashboard
            // 
            grpDashboard.Controls.Add(tableDashboard);
            grpDashboard.Dock = DockStyle.Fill;
            grpDashboard.Location = new Point(28, 67);
            grpDashboard.Margin = new Padding(12, 0, 0, 0);
            grpDashboard.Name = "grpDashboard";
            grpDashboard.Padding = new Padding(10);
            tableLayoutPanel1.SetRowSpan(grpDashboard, 4);
            grpDashboard.Size = new Size(348, 531);
            grpDashboard.TabIndex = 4;
            grpDashboard.TabStop = false;
            grpDashboard.Text = "Tableau de bord";
            // 
            // tableDashboard
            // 
            tableDashboard.ColumnCount = 2;
            tableDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableDashboard.Controls.Add(lblEtatConnexion, 0, 0);
            tableDashboard.Controls.Add(lblNbLigues, 0, 1);
            tableDashboard.Controls.Add(lblNbBureaux, 1, 1);
            tableDashboard.Controls.Add(lblNbUtilisateurs, 0, 2);
            tableDashboard.Dock = DockStyle.Fill;
            tableDashboard.Location = new Point(10, 42);
            tableDashboard.Name = "tableDashboard";
            tableDashboard.RowCount = 3;
            tableDashboard.RowStyles.Add(new RowStyle());
            tableDashboard.RowStyles.Add(new RowStyle());
            tableDashboard.RowStyles.Add(new RowStyle());
            tableDashboard.Size = new Size(328, 479);
            tableDashboard.TabIndex = 0;
            // 
            // lblEtatConnexion
            // 
            lblEtatConnexion.AutoSize = true;
            tableDashboard.SetColumnSpan(lblEtatConnexion, 2);
            lblEtatConnexion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEtatConnexion.Location = new Point(3, 0);
            lblEtatConnexion.Name = "lblEtatConnexion";
            lblEtatConnexion.Padding = new Padding(0, 0, 0, 6);
            lblEtatConnexion.Size = new Size(237, 38);
            lblEtatConnexion.TabIndex = 0;
            lblEtatConnexion.Text = "Base de données : ?";
            // 
            // lblNbLigues
            // 
            lblNbLigues.AutoSize = true;
            lblNbLigues.Location = new Point(3, 38);
            lblNbLigues.Name = "lblNbLigues";
            lblNbLigues.Size = new Size(112, 32);
            lblNbLigues.TabIndex = 1;
            lblNbLigues.Text = "Ligues : ?";
            // 
            // lblNbBureaux
            // 
            lblNbBureaux.AutoSize = true;
            lblNbBureaux.Location = new Point(167, 38);
            lblNbBureaux.Name = "lblNbBureaux";
            lblNbBureaux.Size = new Size(130, 32);
            lblNbBureaux.TabIndex = 2;
            lblNbBureaux.Text = "Bureaux : ?";
            // 
            // lblNbUtilisateurs
            // 
            lblNbUtilisateurs.AutoSize = true;
            tableDashboard.SetColumnSpan(lblNbUtilisateurs, 2);
            lblNbUtilisateurs.Location = new Point(3, 70);
            lblNbUtilisateurs.Name = "lblNbUtilisateurs";
            lblNbUtilisateurs.Padding = new Padding(0, 6, 0, 0);
            lblNbUtilisateurs.Size = new Size(161, 38);
            lblNbUtilisateurs.TabIndex = 3;
            lblNbUtilisateurs.Text = "Utilisateurs : ?";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFichier, mnuLigues, mnuBureaux, mnuUtilisateurs, mnuOutils });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(840, 40);
            menuStrip1.TabIndex = 10;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuFichier
            // 
            mnuFichier.DropDownItems.AddRange(new ToolStripItem[] { mnuFichierQuitter });
            mnuFichier.Name = "mnuFichier";
            mnuFichier.Size = new Size(104, 36);
            mnuFichier.Text = "Fichier";
            // 
            // mnuFichierQuitter
            // 
            mnuFichierQuitter.Name = "mnuFichierQuitter";
            mnuFichierQuitter.Size = new Size(222, 44);
            mnuFichierQuitter.Text = "Quitter";
            mnuFichierQuitter.Click += mnuFichierQuitter_Click;
            // 
            // mnuLigues
            // 
            mnuLigues.Name = "mnuLigues";
            mnuLigues.Size = new Size(102, 36);
            mnuLigues.Text = "Ligues";
            mnuLigues.Click += mnuGestionLigues_Click;
            // 
            // mnuBureaux
            // 
            mnuBureaux.Name = "mnuBureaux";
            mnuBureaux.Size = new Size(120, 36);
            mnuBureaux.Text = "Bureaux";
            mnuBureaux.Click += mnuGestionBureaux_Click;
            // 
            // mnuUtilisateurs
            // 
            mnuUtilisateurs.Name = "mnuUtilisateurs";
            mnuUtilisateurs.Size = new Size(151, 36);
            mnuUtilisateurs.Text = "Utilisateurs";
            mnuUtilisateurs.Click += mnuGestionUtilisateurs_Click;
            // 
            // mnuOutils
            // 
            mnuOutils.DropDownItems.AddRange(new ToolStripItem[] { mnuOutilsTestConnexion });
            mnuOutils.Name = "mnuOutils";
            mnuOutils.Size = new Size(96, 36);
            mnuOutils.Text = "Outils";
            // 
            // mnuOutilsTestConnexion
            // 
            mnuOutilsTestConnexion.Name = "mnuOutilsTestConnexion";
            mnuOutilsTestConnexion.Size = new Size(411, 44);
            mnuOutilsTestConnexion.Text = "Tester connexion MySQL";
            mnuOutilsTestConnexion.Click += mnuOutilsTestConnexion_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(840, 694);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "M2L Intégration - Menu";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            grpDashboard.ResumeLayout(false);
            tableDashboard.ResumeLayout(false);
            tableDashboard.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTestConnexion;
       private Button btnLigues;
        private Button btnUtilisateurs;
       private Button btnBureaux;
       private TableLayoutPanel tableLayoutPanel1;
        private Label lblTitre;
        private Label lblDescription;
        private FlowLayoutPanel flowLayoutPanel1;
       private ToolTip tipMenu;
       private MenuStrip menuStrip1;
     private ToolStripMenuItem mnuLigues;
        private ToolStripMenuItem mnuBureaux;
        private ToolStripMenuItem mnuUtilisateurs;
        private ToolStripMenuItem mnuOutils;
        private ToolStripMenuItem mnuOutilsTestConnexion;
        private ToolStripMenuItem mnuFichier;
        private ToolStripMenuItem mnuFichierQuitter;
       private GroupBox grpDashboard;
        private TableLayoutPanel tableDashboard;
        private Label lblEtatConnexion;
        private Label lblNbLigues;
        private Label lblNbBureaux;
        private Label lblNbUtilisateurs;
    }
}
