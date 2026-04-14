using M2L_PPE2.Models;
using M2L_PPE2.Services;

namespace M2L_PPE2.Forms
{
    /// <summary>
    /// Fenêtre de connexion simple (version Designer) pour rester modifiable dans la boîte à outils.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly UtilisateurService _utilisateurService = new UtilisateurService();

        public Utilisateur? UtilisateurConnecte { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Place le curseur dans le champ login à l'ouverture.
        /// </summary>
        private void LoginForm_Load(object? sender, EventArgs e)
        {
            txtLogin.Focus();
        }

        /// <summary>
        /// Affiche ou masque le mot de passe saisi.
        /// </summary>
        private void btnTogglePassword_Click(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;

            if (txtPassword.UseSystemPasswordChar)
                btnTogglePassword.Text = "Afficher";
            else
                btnTogglePassword.Text = "Masquer";
        }

        /// <summary>
        /// Affiche une aide simple pour la réinitialisation du mot de passe.
        /// </summary>
        private void lnkForgot_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Demandez la réinitialisation du mot de passe via l'administrateur.",
                "Mot de passe oublié",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Vérifie que les champs requis sont renseignés avant authentification.
        /// </summary>
        private bool ChampsValides(out string messageErreur)
        {
            messageErreur = string.Empty;

            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                messageErreur = "Le login est obligatoire.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                messageErreur = "Le mot de passe est obligatoire.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Tente l'authentification et renvoie DialogResult.OK si réussite.
        /// </summary>
        private void btnValider_Click(object? sender, EventArgs e)
        {
            lblErreur.Text = string.Empty;

            if (!ChampsValides(out string messageErreur))
            {
                lblErreur.Text = messageErreur;
                return;
            }

            try
            {
                string login = txtLogin.Text.Trim();
                string mdp = txtPassword.Text;

                Utilisateur? utilisateur = _utilisateurService.Authentifier(login, mdp);

                if (utilisateur == null)
                {
                    lblErreur.Text = "Identifiants invalides ou compte inactif.";
                    txtPassword.Focus();
                    txtPassword.SelectAll();
                    return;
                }

                UtilisateurConnecte = utilisateur;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblErreur.Text = "Erreur de connexion : " + ex.Message;
            }
        }

        /// <summary>
        /// Annule la connexion et ferme la fenêtre.
        /// </summary>
        private void btnAnnuler_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
