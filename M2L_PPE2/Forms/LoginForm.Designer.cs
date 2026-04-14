namespace M2L_PPE2.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitre;
        private Label lblSousTitre;
        private Label lblLogin;
        private TextBox txtLogin;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnTogglePassword;
        private CheckBox chkRemember;
        private LinkLabel lnkForgot;
        private Label lblErreur;
        private Button btnValider;
        private Button btnAnnuler;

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
            lblTitre = new Label();
            lblSousTitre = new Label();
            lblLogin = new Label();
            txtLogin = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnTogglePassword = new Button();
            chkRemember = new CheckBox();
            lnkForgot = new LinkLabel();
            lblErreur = new Label();
            btnValider = new Button();
            btnAnnuler = new Button();
            SuspendLayout();
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitre.Location = new Point(24, 18);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(127, 30);
            lblTitre.TabIndex = 0;
            lblTitre.Text = "Connexion";
            // 
            // lblSousTitre
            // 
            lblSousTitre.AutoSize = true;
            lblSousTitre.ForeColor = Color.DimGray;
            lblSousTitre.Location = new Point(24, 56);
            lblSousTitre.Name = "lblSousTitre";
            lblSousTitre.Size = new Size(255, 15);
            lblSousTitre.TabIndex = 1;
            lblSousTitre.Text = "Connectez-vous pour accéder à l'application.";
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Location = new Point(24, 96);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(39, 15);
            lblLogin.TabIndex = 2;
            lblLogin.Text = "Login";
            // 
            // txtLogin
            // 
            txtLogin.Location = new Point(24, 114);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new Size(380, 23);
            txtLogin.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(24, 150);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(80, 15);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Mot de passe";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(24, 168);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(280, 23);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnTogglePassword
            // 
            btnTogglePassword.Location = new Point(314, 167);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.Size = new Size(90, 25);
            btnTogglePassword.TabIndex = 6;
            btnTogglePassword.Text = "Afficher";
            btnTogglePassword.UseVisualStyleBackColor = true;
            btnTogglePassword.Click += btnTogglePassword_Click;
            // 
            // chkRemember
            // 
            chkRemember.AutoSize = true;
            chkRemember.Location = new Point(24, 204);
            chkRemember.Name = "chkRemember";
            chkRemember.Size = new Size(126, 19);
            chkRemember.TabIndex = 7;
            chkRemember.Text = "Se souvenir de moi";
            chkRemember.UseVisualStyleBackColor = true;
            // 
            // lnkForgot
            // 
            lnkForgot.AutoSize = true;
            lnkForgot.Location = new Point(268, 205);
            lnkForgot.Name = "lnkForgot";
            lnkForgot.Size = new Size(136, 15);
            lnkForgot.TabIndex = 8;
            lnkForgot.TabStop = true;
            lnkForgot.Text = "Mot de passe oublié ?";
            lnkForgot.LinkClicked += lnkForgot_LinkClicked;
            // 
            // lblErreur
            // 
            lblErreur.ForeColor = Color.DarkRed;
            lblErreur.Location = new Point(24, 232);
            lblErreur.Name = "lblErreur";
            lblErreur.Size = new Size(380, 40);
            lblErreur.TabIndex = 9;
            // 
            // btnValider
            // 
            btnValider.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnValider.Location = new Point(218, 287);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(90, 30);
            btnValider.TabIndex = 10;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAnnuler.Location = new Point(314, 287);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(90, 30);
            btnAnnuler.TabIndex = 11;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnValider;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnAnnuler;
            ClientSize = new Size(428, 336);
            Controls.Add(btnAnnuler);
            Controls.Add(btnValider);
            Controls.Add(lblErreur);
            Controls.Add(lnkForgot);
            Controls.Add(chkRemember);
            Controls.Add(btnTogglePassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtLogin);
            Controls.Add(lblLogin);
            Controls.Add(lblSousTitre);
            Controls.Add(lblTitre);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            MinimumSize = new Size(444, 375);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Connexion - M2L Intégration";
            Load += LoginForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
