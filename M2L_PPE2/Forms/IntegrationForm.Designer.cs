namespace M2L_PPE2.Forms
{
    partial class IntegrationForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitreEquipement;
        private GroupBox grpChecklist;
        private CheckBox chkAntivirus;
        private CheckBox chkAgent;
        private CheckBox chkIpAuto;
        private CheckBox chkSauvegarde;
        private CheckBox chkMaj;
        private Label lblCommentaire;
        private TextBox txtCommentaire;
        private Label lblConformite;
        private Button btnEnregistrer;
        private Button btnFermer;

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
            lblTitreEquipement = new Label();
            grpChecklist = new GroupBox();
            chkMaj = new CheckBox();
            chkSauvegarde = new CheckBox();
            chkIpAuto = new CheckBox();
            chkAgent = new CheckBox();
            chkAntivirus = new CheckBox();
            lblCommentaire = new Label();
            txtCommentaire = new TextBox();
            lblConformite = new Label();
            btnEnregistrer = new Button();
            btnFermer = new Button();
            grpChecklist.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitreEquipement
            // 
            lblTitreEquipement.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitreEquipement.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitreEquipement.Location = new Point(12, 12);
            lblTitreEquipement.Name = "lblTitreEquipement";
            lblTitreEquipement.Size = new Size(556, 45);
            lblTitreEquipement.TabIndex = 0;
            lblTitreEquipement.Text = "Équipement :";
            // 
            // grpChecklist
            // 
            grpChecklist.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpChecklist.Controls.Add(chkMaj);
            grpChecklist.Controls.Add(chkSauvegarde);
            grpChecklist.Controls.Add(chkIpAuto);
            grpChecklist.Controls.Add(chkAgent);
            grpChecklist.Controls.Add(chkAntivirus);
            grpChecklist.Location = new Point(12, 60);
            grpChecklist.Name = "grpChecklist";
            grpChecklist.Size = new Size(556, 166);
            grpChecklist.TabIndex = 1;
            grpChecklist.TabStop = false;
            grpChecklist.Text = "Checklist d'intégration";
            // 
            // chkMaj
            // 
            chkMaj.AutoSize = true;
            chkMaj.Location = new Point(16, 131);
            chkMaj.Name = "chkMaj";
            chkMaj.Size = new Size(205, 19);
            chkMaj.TabIndex = 4;
            chkMaj.Text = "Mises à jour automatiques activées";
            chkMaj.UseVisualStyleBackColor = true;
            chkMaj.CheckedChanged += AnyCheckChanged;
            // 
            // chkSauvegarde
            // 
            chkSauvegarde.AutoSize = true;
            chkSauvegarde.Location = new Point(16, 106);
            chkSauvegarde.Name = "chkSauvegarde";
            chkSauvegarde.Size = new Size(127, 19);
            chkSauvegarde.TabIndex = 3;
            chkSauvegarde.Text = "Sauvegarde activée";
            chkSauvegarde.UseVisualStyleBackColor = true;
            chkSauvegarde.CheckedChanged += AnyCheckChanged;
            // 
            // chkIpAuto
            // 
            chkIpAuto.AutoSize = true;
            chkIpAuto.Location = new Point(16, 81);
            chkIpAuto.Name = "chkIpAuto";
            chkIpAuto.Size = new Size(143, 19);
            chkIpAuto.TabIndex = 2;
            chkIpAuto.Text = "IP automatique activée";
            chkIpAuto.UseVisualStyleBackColor = true;
            chkIpAuto.CheckedChanged += AnyCheckChanged;
            // 
            // chkAgent
            // 
            chkAgent.AutoSize = true;
            chkAgent.Location = new Point(16, 56);
            chkAgent.Name = "chkAgent";
            chkAgent.Size = new Size(177, 19);
            chkAgent.TabIndex = 1;
            chkAgent.Text = "Agent d'inventaire installé";
            chkAgent.UseVisualStyleBackColor = true;
            chkAgent.CheckedChanged += AnyCheckChanged;
            // 
            // chkAntivirus
            // 
            chkAntivirus.AutoSize = true;
            chkAntivirus.Location = new Point(16, 31);
            chkAntivirus.Name = "chkAntivirus";
            chkAntivirus.Size = new Size(121, 19);
            chkAntivirus.TabIndex = 0;
            chkAntivirus.Text = "Antivirus installé";
            chkAntivirus.UseVisualStyleBackColor = true;
            chkAntivirus.CheckedChanged += AnyCheckChanged;
            // 
            // lblCommentaire
            // 
            lblCommentaire.AutoSize = true;
            lblCommentaire.Location = new Point(12, 237);
            lblCommentaire.Name = "lblCommentaire";
            lblCommentaire.Size = new Size(81, 15);
            lblCommentaire.TabIndex = 2;
            lblCommentaire.Text = "Commentaire";
            // 
            // txtCommentaire
            // 
            txtCommentaire.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtCommentaire.Location = new Point(12, 255);
            txtCommentaire.Multiline = true;
            txtCommentaire.Name = "txtCommentaire";
            txtCommentaire.ScrollBars = ScrollBars.Vertical;
            txtCommentaire.Size = new Size(556, 92);
            txtCommentaire.TabIndex = 3;
            // 
            // lblConformite
            // 
            lblConformite.AutoSize = true;
            lblConformite.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConformite.Location = new Point(12, 356);
            lblConformite.Name = "lblConformite";
            lblConformite.Size = new Size(92, 15);
            lblConformite.TabIndex = 4;
            lblConformite.Text = "Conforme : OUI";
            // 
            // btnEnregistrer
            // 
            btnEnregistrer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnEnregistrer.Location = new Point(382, 390);
            btnEnregistrer.Name = "btnEnregistrer";
            btnEnregistrer.Size = new Size(90, 30);
            btnEnregistrer.TabIndex = 5;
            btnEnregistrer.Text = "Enregistrer";
            btnEnregistrer.UseVisualStyleBackColor = true;
            btnEnregistrer.Click += btnEnregistrer_Click;
            // 
            // btnFermer
            // 
            btnFermer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnFermer.DialogResult = DialogResult.Cancel;
            btnFermer.Location = new Point(478, 390);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(90, 30);
            btnFermer.TabIndex = 6;
            btnFermer.Text = "Fermer";
            btnFermer.UseVisualStyleBackColor = true;
            btnFermer.Click += btnFermer_Click;
            // 
            // IntegrationForm
            // 
            AcceptButton = btnEnregistrer;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnFermer;
            ClientSize = new Size(580, 432);
            Controls.Add(btnFermer);
            Controls.Add(btnEnregistrer);
            Controls.Add(lblConformite);
            Controls.Add(txtCommentaire);
            Controls.Add(lblCommentaire);
            Controls.Add(grpChecklist);
            Controls.Add(lblTitreEquipement);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            MinimumSize = new Size(596, 471);
            Name = "IntegrationForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Fiche d'intégration";
            Load += IntegrationForm_Load;
            grpChecklist.ResumeLayout(false);
            grpChecklist.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
