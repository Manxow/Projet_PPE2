namespace M2L_PPE2.Forms
{
    partial class BureauxForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvBureaux;
        private Label lblNom;
        private TextBox txtNom;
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
            lblNom = new Label();
            txtNom = new TextBox();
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
            dgvBureaux.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBureaux.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBureaux.Location = new Point(12, 12);
            dgvBureaux.MultiSelect = false;
            dgvBureaux.Name = "dgvBureaux";
            dgvBureaux.ReadOnly = true;
            dgvBureaux.RowHeadersVisible = false;
            dgvBureaux.AllowUserToResizeRows = false;
            dgvBureaux.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBureaux.Size = new Size(760, 250);
            dgvBureaux.TabIndex = 0;
            toolTip1.SetToolTip(dgvBureaux, "Double-clique sur un bureau pour le charger dans le formulaire");
            dgvBureaux.SelectionChanged += dgvBureaux_SelectionChanged;
            // 
            // lblNom
            // 
            lblNom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNom.AutoSize = true;
            lblNom.Location = new Point(12, 280);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(97, 15);
            lblNom.TabIndex = 1;
            lblNom.Text = "Nom du bureau :";
            // 
            // txtNom
            // 
            txtNom.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNom.Location = new Point(115, 277);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(320, 23);
            txtNom.TabIndex = 2;
            toolTip1.SetToolTip(txtNom, "Saisis le nom du bureau");
            // 
            // lblLigue
            // 
            lblLigue.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblLigue.AutoSize = true;
            lblLigue.Location = new Point(455, 280);
            lblLigue.Name = "lblLigue";
            lblLigue.Size = new Size(42, 15);
            lblLigue.TabIndex = 3;
            lblLigue.Text = "Ligue :";
            // 
            // cboLigues
            // 
            cboLigues.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cboLigues.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLigues.FormattingEnabled = true;
            cboLigues.Location = new Point(503, 277);
            cboLigues.Name = "cboLigues";
            cboLigues.Size = new Size(269, 23);
            cboLigues.TabIndex = 4;
            toolTip1.SetToolTip(cboLigues, "Choisis la ligue à laquelle appartient ce bureau");
            // 
            // btnAjouter
            // 
            btnAjouter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAjouter.Location = new Point(12, 320);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(90, 30);
            btnAjouter.TabIndex = 5;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnAjouter, "Ajoute un nouveau bureau");
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnModifier.Location = new Point(108, 320);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(90, 30);
            btnModifier.TabIndex = 6;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnModifier, "Modifie le bureau sélectionné");
            btnModifier.Click += btnModifier_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSupprimer.Location = new Point(204, 320);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(90, 30);
            btnSupprimer.TabIndex = 7;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnSupprimer, "Supprime le bureau sélectionné");
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnVider
            // 
            btnVider.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVider.Location = new Point(300, 320);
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
            btnRetour.Location = new Point(682, 320);
            btnRetour.Name = "btnRetour";
            btnRetour.Size = new Size(90, 30);
            btnRetour.TabIndex = 9;
            btnRetour.Text = "Retour";
            btnRetour.UseVisualStyleBackColor = true;
            toolTip1.SetToolTip(btnRetour, "Revenir au menu principal");
            btnRetour.Click += btnRetour_Click;
            // 
            // BureauxForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 361);
            Controls.Add(btnVider);
            Controls.Add(btnRetour);
            Controls.Add(btnSupprimer);
            Controls.Add(btnModifier);
            Controls.Add(btnAjouter);
            Controls.Add(cboLigues);
            Controls.Add(lblLigue);
            Controls.Add(txtNom);
            Controls.Add(lblNom);
            Controls.Add(dgvBureaux);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(700, 320);
            Name = "BureauxForm";
            Text = "Gestion des bureaux";
            AcceptButton = btnAjouter;
            CancelButton = btnRetour;
            Load += BureauxForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBureaux).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
