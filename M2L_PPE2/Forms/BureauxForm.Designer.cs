namespace M2L_PPE2.Forms
{
    partial class BureauxForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvBureaux;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblBatiment;
        private TextBox txtBatiment;
        private Label lblEtage;
        private TextBox txtEtage;
        private Label lblSalle;
        private TextBox txtSalle;
        private Label lblLigue;
        private ComboBox cboLigues;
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
            dgvBureaux = new DataGridView();
            lblCode = new Label();
            txtCode = new TextBox();
            lblBatiment = new Label();
            txtBatiment = new TextBox();
            lblEtage = new Label();
            txtEtage = new TextBox();
            lblSalle = new Label();
            txtSalle = new TextBox();
            lblLigue = new Label();
            cboLigues = new ComboBox();
            btnAjouter = new Button();
            btnModifier = new Button();
            btnSupprimer = new Button();
            btnVider = new Button();
            btnRetour = new Button();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dgvBureaux).BeginInit();
            SuspendLayout();
            // 
            // dgvBureaux
            // 
            dgvBureaux.AllowUserToAddRows = false;
            dgvBureaux.AllowUserToDeleteRows = false;
            dgvBureaux.AllowUserToResizeRows = false;
            dgvBureaux.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBureaux.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBureaux.Location = new Point(12, 12);
            dgvBureaux.MultiSelect = false;
            dgvBureaux.Name = "dgvBureaux";
            dgvBureaux.ReadOnly = true;
            dgvBureaux.RowHeadersVisible = false;
            dgvBureaux.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBureaux.Size = new Size(760, 225);
            dgvBureaux.TabIndex = 0;
            toolTip1.SetToolTip(dgvBureaux, "Double-clique sur un bureau pour le charger dans le formulaire");
            dgvBureaux.SelectionChanged += dgvBureaux_SelectionChanged;
            // 
            // lblCode
            // 
            lblCode.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCode.AutoSize = true;
            lblCode.Location = new Point(12, 248);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(75, 15);
            lblCode.TabIndex = 1;
            lblCode.Text = "Code bureau";
            // 
            // txtCode
            // 
            txtCode.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtCode.Location = new Point(110, 245);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(180, 23);
            txtCode.TabIndex = 2;
            toolTip1.SetToolTip(txtCode, "Saisis le code bureau");
            // 
            // lblBatiment
            // 
            lblBatiment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblBatiment.AutoSize = true;
            lblBatiment.Location = new Point(12, 277);
            lblBatiment.Name = "lblBatiment";
            lblBatiment.Size = new Size(55, 15);
            lblBatiment.TabIndex = 3;
            lblBatiment.Text = "Bâtiment";
            // 
            // txtBatiment
            // 
            txtBatiment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtBatiment.Location = new Point(110, 274);
            txtBatiment.Name = "txtBatiment";
            txtBatiment.Size = new Size(180, 23);
            txtBatiment.TabIndex = 4;
            toolTip1.SetToolTip(txtBatiment, "Saisis le bâtiment");
            // 
            // lblEtage
            // 
            lblEtage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblEtage.AutoSize = true;
            lblEtage.Location = new Point(320, 248);
            lblEtage.Name = "lblEtage";
            lblEtage.Size = new Size(36, 15);
            lblEtage.TabIndex = 5;
            lblEtage.Text = "Étage";
            // 
            // txtEtage
            // 
            txtEtage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtEtage.Location = new Point(390, 245);
            txtEtage.Name = "txtEtage";
            txtEtage.Size = new Size(120, 23);
            txtEtage.TabIndex = 6;
            toolTip1.SetToolTip(txtEtage, "Saisis l'étage");
            // 
            // lblSalle
            // 
            lblSalle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSalle.AutoSize = true;
            lblSalle.Location = new Point(320, 277);
            lblSalle.Name = "lblSalle";
            lblSalle.Size = new Size(31, 15);
            lblSalle.TabIndex = 7;
            lblSalle.Text = "Salle";
            // 
            // txtSalle
            // 
            txtSalle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtSalle.Location = new Point(390, 274);
            txtSalle.Name = "txtSalle";
            txtSalle.Size = new Size(120, 23);
            txtSalle.TabIndex = 8;
            toolTip1.SetToolTip(txtSalle, "Saisis le numéro de salle");
            // 
            // lblLigue
            // 
            lblLigue.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLigue.AutoSize = true;
            lblLigue.Location = new Point(535, 248);
            lblLigue.Name = "lblLigue";
            lblLigue.Size = new Size(42, 15);
            lblLigue.TabIndex = 9;
            lblLigue.Text = "Ligue :";
            // 
            // cboLigues
            // 
            cboLigues.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cboLigues.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLigues.FormattingEnabled = true;
            cboLigues.Location = new Point(583, 245);
            cboLigues.Name = "cboLigues";
            cboLigues.Size = new Size(189, 23);
            cboLigues.TabIndex = 10;
            toolTip1.SetToolTip(cboLigues, "Choisis la ligue à laquelle appartient ce bureau");
            // 
            // btnAjouter
            // 
            btnAjouter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAjouter.Location = new Point(12, 320);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(90, 30);
            btnAjouter.TabIndex = 11;
            btnAjouter.Text = "Ajouter";
            toolTip1.SetToolTip(btnAjouter, "Ajoute un nouveau bureau");
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnModifier.Location = new Point(108, 320);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(90, 30);
            btnModifier.TabIndex = 12;
            btnModifier.Text = "Modifier";
            toolTip1.SetToolTip(btnModifier, "Modifie le bureau sélectionné");
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSupprimer.Location = new Point(204, 320);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(90, 30);
            btnSupprimer.TabIndex = 13;
            btnSupprimer.Text = "Supprimer";
            toolTip1.SetToolTip(btnSupprimer, "Supprime le bureau sélectionné");
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnVider
            // 
            btnVider.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVider.Location = new Point(300, 320);
            btnVider.Name = "btnVider";
            btnVider.Size = new Size(90, 30);
            btnVider.TabIndex = 14;
            btnVider.Text = "Vider";
            toolTip1.SetToolTip(btnVider, "Réinitialise le formulaire sans supprimer");
            btnVider.UseVisualStyleBackColor = true;
            btnVider.Click += btnVider_Click;
            // 
            // btnRetour
            // 
            btnRetour.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRetour.Location = new Point(682, 320);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(90, 30);
            btnRetour.TabIndex = 15;
            btnRetour.Text = "Retour";
            toolTip1.SetToolTip(btnRetour, "Revenir au menu principal");
            btnRetour.UseVisualStyleBackColor = true;
            btnRetour.Click += btnRetour_Click;
            // 
            // BureauxForm
            // 
            AcceptButton = btnAjouter;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnRetour;
            ClientSize = new Size(784, 361);
            Controls.Add(btnVider);
            Controls.Add(btnRetour);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(cboLigues);
            Controls.Add(lblLigue);
            Controls.Add(txtSalle);
            Controls.Add(lblSalle);
            Controls.Add(txtEtage);
            Controls.Add(lblEtage);
            Controls.Add(txtBatiment);
            Controls.Add(lblBatiment);
            Controls.Add(txtCode);
            Controls.Add(lblCode);
            Controls.Add(dgvBureaux);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(700, 400);
            Name = "BureauxForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion des bureaux";
            Load += BureauxForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBureaux).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
