namespace M2L_PPE2.Forms
{
    partial class UtilisateursForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvUtilisateurs;
        private Label lblLogin;
        private TextBox txtLogin;
        private Label lblMotDePasse;
        private TextBox txtMotDePasse;
        private Label lblRole;
        private ComboBox cboRole;
        private CheckBox chkActif;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnSupprimer;
        private Button btnVider;
        private Button btnRetour;
        private ToolTip toolTip1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgvUtilisateurs = new DataGridView();
            lblLogin = new Label();
            txtLogin = new TextBox();
            lblMotDePasse = new Label();
            txtMotDePasse = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            chkActif = new CheckBox();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnVider = new Button();
            btnRetour = new Button();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dgvUtilisateurs).BeginInit();
            SuspendLayout();
            // 
            // dgvUtilisateurs
            // 
            dgvUtilisateurs.AllowUserToAddRows = false;
            dgvUtilisateurs.AllowUserToDeleteRows = false;
            dgvUtilisateurs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUtilisateurs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUtilisateurs.Location = new Point(12, 12);
            dgvUtilisateurs.MultiSelect = false;
            dgvUtilisateurs.Name = "dgvUtilisateurs";
            dgvUtilisateurs.ReadOnly = true;
            dgvUtilisateurs.RowHeadersVisible = false;
            dgvUtilisateurs.AllowUserToResizeRows = false;
            dgvUtilisateurs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUtilisateurs.Size = new Size(760, 260);
            dgvUtilisateurs.TabIndex = 0;
            toolTip1.SetToolTip(dgvUtilisateurs, "Double-clique sur un utilisateur pour le charger dans le formulaire");
            dgvUtilisateurs.SelectionChanged += dgvUtilisateurs_SelectionChanged;
            // 
            // lblLogin
            // 
            lblLogin.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(12, 288);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(43, 15);
            lblLogin.TabIndex = 1;
            lblLogin.Text = "Login :";
            // 
            // txtLogin
            // 
            txtLogin.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtLogin.Location = new Point(96, 285);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(200, 23);
            txtLogin.TabIndex = 2;
            toolTip1.SetToolTip(txtLogin, "Identifiant unique de connexion");
            // 
            // lblMotDePasse
            // 
            lblMotDePasse.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMotDePasse.AutoSize = true;
            lblMotDePasse.Location = new Point(12, 320);
            lblMotDePasse.Name = "lblMotDePasse";
            lblMotDePasse.Size = new Size(79, 15);
            lblMotDePasse.TabIndex = 3;
            lblMotDePasse.Text = "Mot de passe";
            // 
            // txtMotDePasse
            // 
            txtMotDePasse.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtMotDePasse.Location = new Point(96, 317);
            txtMotDePasse.Name = "txtMotDePasse";
            txtMotDePasse.PasswordChar = '*';
            txtMotDePasse.Size = new Size(200, 23);
            txtMotDePasse.TabIndex = 4;
            toolTip1.SetToolTip(txtMotDePasse, "Laisse vide pour ne pas changer le mot de passe en modification");
            // 
            // lblRole
            // 
            lblRole.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblRole.AutoSize = true;
            lblRole.Location = new Point(320, 288);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(35, 15);
            lblRole.TabIndex = 5;
            lblRole.Text = "Rôle :";
            // 
            // cboRole — réduit pour ne pas chevaucher les boutons
            // 
            cboRole.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.FormattingEnabled = true;
            cboRole.Location = new Point(375, 285);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(100, 23);
            cboRole.TabIndex = 6;
            toolTip1.SetToolTip(cboRole, "Choisis le rôle de l'utilisateur");
            // 
            // chkActif
            // 
            chkActif.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkActif.AutoSize = true;
            chkActif.Location = new Point(375, 319);
            chkActif.Name = "chkActif";
            chkActif.Size = new Size(52, 19);
            chkActif.TabIndex = 7;
            chkActif.Text = "Actif";
            chkActif.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(chkActif, "Décoche pour désactiver l'accès (compte inactif)");
            // 
            // btnAjouter — décalé à droite après cboRole
            // 
            btnAjouter.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAjouter.Location = new Point(502, 285);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(90, 30);
            btnAjouter.TabIndex = 8;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnAjouter, "Ajoute un nouvel utilisateur");
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnModifier.Location = new Point(598, 285);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(90, 30);
            btnModifier.TabIndex = 9;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnModifier, "Modifie l'utilisateur sélectionné");
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSupprimer.Location = new Point(692, 285);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(90, 30);
            btnSupprimer.TabIndex = 10;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnSupprimer, "Supprime l'utilisateur sélectionné");
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnVider
            // 
            btnVider.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVider.Location = new Point(692, 317);
            btnVider.Name = "btnVider";
            btnVider.Size = new Size(90, 30);
            btnVider.TabIndex = 11;
            btnVider.Text = "Vider";
            btnVider.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnVider, "Réinitialise le formulaire sans supprimer");
            btnVider.Click += btnVider_Click;
            // 
            // btnRetour
            // 
            btnRetour.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRetour.Location = new Point(598, 317);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(90, 30);
            btnRetour.TabIndex = 12;
            btnRetour.Text = "Retour";
            btnRetour.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnRetour, "Revenir au menu principal");
            btnRetour.Click += btnRetour_Click;
            // 
            // UtilisateursForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 371);
            Controls.Add(btnVider);
            Controls.Add(btnRetour);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(chkActif);
            Controls.Add(cboRole);
            Controls.Add(lblRole);
            Controls.Add(txtMotDePasse);
            Controls.Add(lblMotDePasse);
            Controls.Add(txtLogin);
            Controls.Add(lblLogin);
            Controls.Add(dgvUtilisateurs);
            MinimumSize = new Size(700, 410);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Name = "UtilisateursForm";
            Text = "Gestion des utilisateurs";
            StartPosition = FormStartPosition.CenterParent;
            AcceptButton = btnAjouter;
            CancelButton = btnRetour;
            Load += UtilisateursForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUtilisateurs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
