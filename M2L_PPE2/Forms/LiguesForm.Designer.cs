namespace M2L_PPE2.Forms
{
    partial class LiguesForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvLigues;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblNom;
        private TextBox txtNom;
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
            dgvLigues = new DataGridView();
            lblCode = new Label();
            txtCode = new TextBox();
            lblNom = new Label();
            txtNom = new TextBox();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnVider = new Button();
            btnRetour = new Button();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dgvLigues).BeginInit();
            SuspendLayout();
            // 
            // dgvLigues
            // 
            dgvLigues.AllowUserToAddRows = false;
            dgvLigues.AllowUserToDeleteRows = false;
            dgvLigues.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLigues.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLigues.Location = new Point(12, 12);
            dgvLigues.MultiSelect = false;
            dgvLigues.Name = "dgvLigues";
            dgvLigues.ReadOnly = true;
            dgvLigues.RowHeadersVisible = false;
            dgvLigues.AllowUserToResizeRows = false;
            dgvLigues.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLigues.Size = new Size(560, 240);
            dgvLigues.TabIndex = 0;
            toolTip1.SetToolTip(dgvLigues, "Double-clique sur une ligne pour la charger dans le formulaire");
            dgvLigues.SelectionChanged += dgvLigues_SelectionChanged;
            // 
            // lblCode
            // 
            lblCode.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCode.AutoSize = true;
            lblCode.Location = new Point(12, 266);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(76, 15);
            lblCode.TabIndex = 1;
            lblCode.Text = "Code ligue :";
            // 
            // txtCode
            // 
            txtCode.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtCode.Location = new Point(106, 263);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(466, 23);
            txtCode.TabIndex = 2;
            toolTip1.SetToolTip(txtCode, "Saisis le code de la ligue");
            // 
            // lblNom
            // 
            lblNom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNom.AutoSize = true;
            lblNom.Location = new Point(12, 295);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(88, 15);
            lblNom.TabIndex = 3;
            lblNom.Text = "Nom de ligue :";
            // 
            // txtNom
            // 
            txtNom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNom.Location = new Point(106, 292);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(466, 23);
            txtNom.TabIndex = 4;
            toolTip1.SetToolTip(txtNom, "Saisis le nom de la ligue");
            // 
            // btnAjouter
            // 
            btnAjouter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAjouter.Location = new Point(12, 326);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(90, 30);
            btnAjouter.TabIndex = 5;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnAjouter, "Ajoute une nouvelle ligue");
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnModifier.Location = new Point(108, 326);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(90, 30);
            btnModifier.TabIndex = 6;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnModifier, "Modifie la ligue sélectionnée");
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSupprimer.Location = new Point(204, 326);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(90, 30);
            btnSupprimer.TabIndex = 7;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnSupprimer, "Supprime la ligue sélectionnée");
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnVider
            // 
            btnVider.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVider.Location = new Point(300, 326);
            btnVider.Name = "btnVider";
            btnVider.Size = new Size(90, 30);
            btnVider.TabIndex = 8;
            btnVider.Text = "Vider";
            btnVider.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnVider, "Réinitialise le formulaire sans supprimer");
            btnVider.Click += btnVider_Click;
            // 
            // btnRetour
            // 
            btnRetour.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRetour.Location = new Point(482, 326);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(90, 30);
            btnRetour.TabIndex = 9;
            btnRetour.Text = "Retour";
            btnRetour.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnRetour, "Revenir au menu principal");
            btnRetour.Click += btnRetour_Click;
            // 
            // LiguesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 371);
            Controls.Add(btnVider);
            Controls.Add(btnRetour);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(txtNom);
            Controls.Add(lblNom);
            Controls.Add(txtCode);
            Controls.Add(lblCode);
            Controls.Add(dgvLigues);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(500, 410);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Name = "LiguesForm";
            Text = "Gestion des ligues";
            AcceptButton = btnAjouter;
            CancelButton = btnRetour;
            Load += LiguesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLigues).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
