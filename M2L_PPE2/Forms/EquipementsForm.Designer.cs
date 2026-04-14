namespace M2L_PPE2.Forms
{
    partial class EquipementsForm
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
            dgvEquipements = new DataGridView();
            lblFiltreLigue = new Label();
            cboFiltreLigue = new ComboBox();
            lblFiltreBureau = new Label();
            cboFiltreBureau = new ComboBox();
            lblFiltreType = new Label();
            cboFiltreType = new ComboBox();
            lblFiltreConformite = new Label();
            cboFiltreConformite = new ComboBox();
            btnReinitialiserFiltres = new Button();
            lblType = new Label();
            cboType = new ComboBox();
            lblInventaire = new Label();
            txtInventaire = new TextBox();
            lblMarque = new Label();
            txtMarque = new TextBox();
            lblModele = new Label();
            txtModele = new TextBox();
            lblSerie = new Label();
            txtSerie = new TextBox();
            lblPrise = new Label();
            txtPrise = new TextBox();
            lblReseau = new Label();
            txtReseau = new TextBox();
            lblStatut = new Label();
            cboStatut = new ComboBox();
            lblBureau = new Label();
            cboBureau = new ComboBox();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnIntegration = new Button();
            btnSupprimer = new Button();
            btnVider = new Button();
            btnRetour = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEquipements).BeginInit();
            SuspendLayout();
            // 
            // dgvEquipements
            // 
            dgvEquipements.AllowUserToAddRows = false;
            dgvEquipements.AllowUserToDeleteRows = false;
            dgvEquipements.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEquipements.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipements.Location = new Point(12, 45);
            dgvEquipements.MultiSelect = false;
            dgvEquipements.Name = "dgvEquipements";
            dgvEquipements.ReadOnly = true;
            dgvEquipements.RowHeadersVisible = false;
            dgvEquipements.RowTemplate.Height = 25;
            dgvEquipements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipements.Size = new Size(920, 247);
            dgvEquipements.TabIndex = 0;
            dgvEquipements.SelectionChanged += dgvEquipements_SelectionChanged;
            // 
            // lblFiltreLigue
            // 
            lblFiltreLigue.AutoSize = true;
            lblFiltreLigue.Location = new Point(12, 16);
            lblFiltreLigue.Name = "lblFiltreLigue";
            lblFiltreLigue.Size = new Size(39, 15);
            lblFiltreLigue.TabIndex = 1;
            lblFiltreLigue.Text = "Ligue";
            // 
            // cboFiltreLigue
            // 
            cboFiltreLigue.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltreLigue.FormattingEnabled = true;
            cboFiltreLigue.Location = new Point(57, 12);
            cboFiltreLigue.Name = "cboFiltreLigue";
            cboFiltreLigue.Size = new Size(170, 23);
            cboFiltreLigue.TabIndex = 2;
            cboFiltreLigue.SelectedIndexChanged += cboFiltreLigue_SelectedIndexChanged;
            // 
            // lblFiltreBureau
            // 
            lblFiltreBureau.AutoSize = true;
            lblFiltreBureau.Location = new Point(238, 16);
            lblFiltreBureau.Name = "lblFiltreBureau";
            lblFiltreBureau.Size = new Size(43, 15);
            lblFiltreBureau.TabIndex = 3;
            lblFiltreBureau.Text = "Bureau";
            // 
            // cboFiltreBureau
            // 
            cboFiltreBureau.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltreBureau.FormattingEnabled = true;
            cboFiltreBureau.Location = new Point(287, 12);
            cboFiltreBureau.Name = "cboFiltreBureau";
            cboFiltreBureau.Size = new Size(150, 23);
            cboFiltreBureau.TabIndex = 4;
            cboFiltreBureau.SelectedIndexChanged += cboFiltreBureau_SelectedIndexChanged;
            // 
            // lblFiltreType
            // 
            lblFiltreType.AutoSize = true;
            lblFiltreType.Location = new Point(448, 16);
            lblFiltreType.Name = "lblFiltreType";
            lblFiltreType.Size = new Size(31, 15);
            lblFiltreType.TabIndex = 5;
            lblFiltreType.Text = "Type";
            // 
            // cboFiltreType
            // 
            cboFiltreType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltreType.FormattingEnabled = true;
            cboFiltreType.Location = new Point(485, 12);
            cboFiltreType.Name = "cboFiltreType";
            cboFiltreType.Size = new Size(105, 23);
            cboFiltreType.TabIndex = 6;
            cboFiltreType.SelectedIndexChanged += cboFiltreType_SelectedIndexChanged;
            // 
            // lblFiltreConformite
            // 
            lblFiltreConformite.AutoSize = true;
            lblFiltreConformite.Location = new Point(596, 16);
            lblFiltreConformite.Name = "lblFiltreConformite";
            lblFiltreConformite.Size = new Size(70, 15);
            lblFiltreConformite.TabIndex = 7;
            lblFiltreConformite.Text = "Conformité";
            // 
            // cboFiltreConformite
            // 
            cboFiltreConformite.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltreConformite.FormattingEnabled = true;
            cboFiltreConformite.Location = new Point(672, 12);
            cboFiltreConformite.Name = "cboFiltreConformite";
            cboFiltreConformite.Size = new Size(110, 23);
            cboFiltreConformite.TabIndex = 8;
            cboFiltreConformite.SelectedIndexChanged += cboFiltreConformite_SelectedIndexChanged;
            // 
            // btnReinitialiserFiltres
            // 
            btnReinitialiserFiltres.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReinitialiserFiltres.Location = new Point(800, 11);
            btnReinitialiserFiltres.Name = "btnReinitialiserFiltres";
            btnReinitialiserFiltres.Size = new Size(124, 25);
            btnReinitialiserFiltres.TabIndex = 9;
            btnReinitialiserFiltres.Text = "Réinitialiser";
            btnReinitialiserFiltres.UseVisualStyleBackColor = true;
            btnReinitialiserFiltres.Click += btnReinitialiserFiltres_Click;
            // 
            // lblType
            // 
            lblType.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblType.AutoSize = true;
            lblType.Location = new Point(12, 310);
            lblType.Name = "lblType";
            lblType.Size = new Size(50, 15);
            lblType.TabIndex = 10;
            lblType.Text = "Type :";
            // 
            // cboType
            // 
            cboType.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.FormattingEnabled = true;
            cboType.Location = new Point(110, 307);
            cboType.Name = "cboType";
            cboType.Size = new Size(160, 23);
            cboType.TabIndex = 11;
            // 
            // lblInventaire
            // 
            lblInventaire.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblInventaire.AutoSize = true;
            lblInventaire.Location = new Point(12, 340);
            lblInventaire.Name = "lblInventaire";
            lblInventaire.Size = new Size(92, 15);
            lblInventaire.TabIndex = 12;
            lblInventaire.Text = "N° inventaire :";
            // 
            // txtInventaire
            // 
            txtInventaire.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtInventaire.Location = new Point(110, 337);
            txtInventaire.Name = "txtInventaire";
            txtInventaire.Size = new Size(160, 23);
            txtInventaire.TabIndex = 13;
            // 
            // lblMarque
            // 
            lblMarque.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMarque.AutoSize = true;
            lblMarque.Location = new Point(12, 370);
            lblMarque.Name = "lblMarque";
            lblMarque.Size = new Size(54, 15);
            lblMarque.TabIndex = 14;
            lblMarque.Text = "Marque :";
            // 
            // txtMarque
            // 
            txtMarque.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtMarque.Location = new Point(110, 367);
            txtMarque.Name = "txtMarque";
            txtMarque.Size = new Size(160, 23);
            txtMarque.TabIndex = 15;
            // 
            // lblModele
            // 
            lblModele.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblModele.AutoSize = true;
            lblModele.Location = new Point(12, 400);
            lblModele.Name = "lblModele";
            lblModele.Size = new Size(50, 15);
            lblModele.TabIndex = 16;
            lblModele.Text = "Modèle :";
            // 
            // txtModele
            // 
            txtModele.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtModele.Location = new Point(110, 397);
            txtModele.Name = "txtModele";
            txtModele.Size = new Size(160, 23);
            txtModele.TabIndex = 17;
            // 
            // lblSerie
            // 
            lblSerie.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSerie.AutoSize = true;
            lblSerie.Location = new Point(12, 430);
            lblSerie.Name = "lblSerie";
            lblSerie.Size = new Size(57, 15);
            lblSerie.TabIndex = 18;
            lblSerie.Text = "N° série :";
            // 
            // txtSerie
            // 
            txtSerie.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtSerie.Location = new Point(110, 427);
            txtSerie.Name = "txtSerie";
            txtSerie.Size = new Size(160, 23);
            txtSerie.TabIndex = 19;
            // 
            // lblPrise
            // 
            lblPrise.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPrise.AutoSize = true;
            lblPrise.Location = new Point(12, 460);
            lblPrise.Name = "lblPrise";
            lblPrise.Size = new Size(52, 15);
            lblPrise.TabIndex = 20;
            lblPrise.Text = "N° prise :";
            // 
            // txtPrise
            // 
            txtPrise.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtPrise.Location = new Point(110, 457);
            txtPrise.Name = "txtPrise";
            txtPrise.Size = new Size(160, 23);
            txtPrise.TabIndex = 21;
            // 
            // lblReseau
            // 
            lblReseau.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblReseau.AutoSize = true;
            lblReseau.Location = new Point(12, 490);
            lblReseau.Name = "lblReseau";
            lblReseau.Size = new Size(76, 15);
            lblReseau.TabIndex = 22;
            lblReseau.Text = "Nom réseau :";
            // 
            // txtReseau
            // 
            txtReseau.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtReseau.Location = new Point(110, 487);
            txtReseau.Name = "txtReseau";
            txtReseau.Size = new Size(160, 23);
            txtReseau.TabIndex = 23;
            // 
            // lblStatut
            // 
            lblStatut.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatut.AutoSize = true;
            lblStatut.Location = new Point(320, 310);
            lblStatut.Name = "lblStatut";
            lblStatut.Size = new Size(50, 15);
            lblStatut.TabIndex = 24;
            lblStatut.Text = "Statut :";
            // 
            // cboStatut
            // 
            cboStatut.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboStatut.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatut.FormattingEnabled = true;
            cboStatut.Location = new Point(430, 307);
            cboStatut.Name = "cboStatut";
            cboStatut.Size = new Size(155, 23);
            cboStatut.TabIndex = 25;
            // 
            // lblBureau
            // 
            lblBureau.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblBureau.AutoSize = true;
            lblBureau.Location = new Point(320, 340);
            lblBureau.Name = "lblBureau";
            lblBureau.Size = new Size(52, 15);
            lblBureau.TabIndex = 26;
            lblBureau.Text = "Bureau :";
            // 
            // cboBureau
            // 
            cboBureau.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboBureau.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBureau.FormattingEnabled = true;
            cboBureau.Location = new Point(430, 337);
            cboBureau.Name = "cboBureau";
            cboBureau.Size = new Size(155, 23);
            cboBureau.TabIndex = 27;
            // 
            // btnAjouter
            // 
            btnAjouter.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAjouter.Location = new Point(620, 307);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(90, 30);
            btnAjouter.TabIndex = 28;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnModifier.Location = new Point(716, 307);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(90, 30);
            btnModifier.TabIndex = 29;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnIntegration
            // 
            btnIntegration.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnIntegration.Location = new Point(620, 343);
            btnIntegration.Name = "btnIntegration";
            btnIntegration.Size = new Size(186, 30);
            btnIntegration.TabIndex = 30;
            btnIntegration.Text = "Fiche d'intégration";
            btnIntegration.UseVisualStyleBackColor = true;
            btnIntegration.Click += btnIntegration_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSupprimer.Location = new Point(812, 307);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(90, 30);
            btnSupprimer.TabIndex = 31;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnVider
            // 
            btnVider.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVider.Location = new Point(812, 343);
            btnVider.Name = "btnVider";
            btnVider.Size = new Size(90, 30);
            btnVider.TabIndex = 32;
            btnVider.Text = "Vider";
            btnVider.UseVisualStyleBackColor = true;
            btnVider.Click += btnVider_Click;
            // 
            // btnRetour
            // 
            btnRetour.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRetour.Location = new Point(812, 379);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(90, 30);
            btnRetour.TabIndex = 33;
            btnRetour.Text = "Retour";
            btnRetour.UseVisualStyleBackColor = true;
            btnRetour.Click += btnRetour_Click;
            // 
            // EquipementsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(944, 531);
            Controls.Add(btnRetour);
            Controls.Add(btnVider);
            Controls.Add(btnSupprimer);
            Controls.Add(btnIntegration);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(cboBureau);
            Controls.Add(lblBureau);
            Controls.Add(cboStatut);
            Controls.Add(lblStatut);
            Controls.Add(txtReseau);
            Controls.Add(lblReseau);
            Controls.Add(txtPrise);
            Controls.Add(lblPrise);
            Controls.Add(txtSerie);
            Controls.Add(lblSerie);
            Controls.Add(txtModele);
            Controls.Add(lblModele);
            Controls.Add(txtMarque);
            Controls.Add(lblMarque);
            Controls.Add(txtInventaire);
            Controls.Add(lblInventaire);
            Controls.Add(cboType);
            Controls.Add(lblType);
            Controls.Add(btnReinitialiserFiltres);
            Controls.Add(cboFiltreConformite);
            Controls.Add(lblFiltreConformite);
            Controls.Add(cboFiltreType);
            Controls.Add(lblFiltreType);
            Controls.Add(cboFiltreBureau);
            Controls.Add(lblFiltreBureau);
            Controls.Add(cboFiltreLigue);
            Controls.Add(lblFiltreLigue);
            Controls.Add(dgvEquipements);
            MinimumSize = new Size(780, 570);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Name = "EquipementsForm";
            Text = "Gestion des équipements";
            AcceptButton = btnAjouter;
            CancelButton = btnRetour;
            Load += EquipementsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEquipements).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEquipements;
        private Label lblFiltreLigue;
        private ComboBox cboFiltreLigue;
        private Label lblFiltreBureau;
        private ComboBox cboFiltreBureau;
        private Label lblFiltreType;
        private ComboBox cboFiltreType;
        private Label lblFiltreConformite;
        private ComboBox cboFiltreConformite;
        private Button btnReinitialiserFiltres;
        private Label lblType;
        private ComboBox cboType;
        private Label lblInventaire;
        private TextBox txtInventaire;
        private Label lblMarque;
        private TextBox txtMarque;
        private Label lblModele;
        private TextBox txtModele;
        private Label lblSerie;
        private TextBox txtSerie;
        private Label lblPrise;
        private TextBox txtPrise;
        private Label lblReseau;
        private TextBox txtReseau;
        private Label lblStatut;
        private ComboBox cboStatut;
        private Label lblBureau;
        private ComboBox cboBureau;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnIntegration;
        private Button btnSupprimer;
        private Button btnVider;
        private Button btnRetour;
    }
}
