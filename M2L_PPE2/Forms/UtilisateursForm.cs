using M2L_PPE2.Models;
using M2L_PPE2.Services;

namespace M2L_PPE2.Forms
{
    /// <summary>
    /// Fenêtre CRUD Utilisateurs (version simple BTS).
    /// </summary>
    public partial class UtilisateursForm : M2L_PPE2.BaseForm
    {
        // Service métier utilisateurs
        private readonly UtilisateurService _utilisateurService = new UtilisateurService();
        // Utilisateur sélectionné dans la grille
        private Utilisateur? _selection;

        // Constantes pour les messages d'erreur
        private const string MsgLoginObligatoire = "Le login est obligatoire.";
        private const string MsgMdpObligatoire = "Le mot de passe est obligatoire à l'ajout.";
        private const string MsgErreurAjout = "Erreur lors de l'ajout :\n";
        private const string MsgErreurModification = "Erreur lors de la modification :\n";
        private const string MsgErreurSuppression = "Erreur lors de la suppression :\n";
        private const string MsgSelectionModifier = "Sélectionne un utilisateur à modifier.";
        private const string MsgSelectionSupprimer = "Sélectionne un utilisateur à supprimer.";
        private const string MsgSuccesAjout = "Utilisateur ajouté avec succès.";
        private const string MsgSuccesModification = "Utilisateur modifié avec succès.";
        private const string MsgSuccesSuppression = "Utilisateur supprimé avec succès.";

        // Constructeur du formulaire
        public UtilisateursForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
            cboRole.Items.Add("ADMIN");
            cboRole.Items.Add("TECHNICIEN");
            cboRole.SelectedIndex = 1;
            MettreAJourBoutons(); // Met à jour l'état des boutons
        }

        // Active/désactive les boutons Modifier et Supprimer selon la sélection
        private void MettreAJourBoutons()
        {
            btnModifier.Enabled = _selection != null;
            btnSupprimer.Enabled = _selection != null;
        }

        // Chargement du formulaire
        private void UtilisateursForm_Load(object sender, EventArgs e)
        {
            RafraichirUtilisateurs();
            txtLogin.Focus();
        }

        // Rafraîchit la grille des utilisateurs
        private void RafraichirUtilisateurs()
        {
            List<Utilisateur> utilisateurs = _utilisateurService.ListerUtilisateurs();
            dgvUtilisateurs.DataSource = null;
            dgvUtilisateurs.AutoGenerateColumns = true;
            dgvUtilisateurs.DataSource = utilisateurs;
            ConfigurerGrille();
            ReinitialiserFormulaire();
        }

        // Mise en forme de la grille
        private void ConfigurerGrille()
        {
            dgvUtilisateurs.RowHeadersVisible = false;
            dgvUtilisateurs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvUtilisateurs.Columns.Contains(nameof(Utilisateur.IdUtilisateur)))
            {
                dgvUtilisateurs.Columns[nameof(Utilisateur.IdUtilisateur)].HeaderText = "ID";
                dgvUtilisateurs.Columns[nameof(Utilisateur.IdUtilisateur)].FillWeight = 20;
            }
            if (dgvUtilisateurs.Columns.Contains(nameof(Utilisateur.LoginUtilisateur)))
                dgvUtilisateurs.Columns[nameof(Utilisateur.LoginUtilisateur)].HeaderText = "Login";
            if (dgvUtilisateurs.Columns.Contains(nameof(Utilisateur.RoleUtilisateur)))
                dgvUtilisateurs.Columns[nameof(Utilisateur.RoleUtilisateur)].HeaderText = "Rôle";
            if (dgvUtilisateurs.Columns.Contains(nameof(Utilisateur.Actif)))
            {
                dgvUtilisateurs.Columns[nameof(Utilisateur.Actif)].HeaderText = "Actif";
                dgvUtilisateurs.Columns[nameof(Utilisateur.Actif)].FillWeight = 15;
            }
            if (dgvUtilisateurs.Columns.Contains("MotDePasseHash"))
                dgvUtilisateurs.Columns["MotDePasseHash"].Visible = false;
        }

        // Réinitialise le formulaire (sélection, champs)
        private void ReinitialiserFormulaire()
        {
            dgvUtilisateurs.ClearSelection();
            _selection = null;
            txtLogin.Clear();
            txtMotDePasse.Clear();
            cboRole.SelectedIndex = 1;
            chkActif.Checked = true;
            MettreAJourBoutons();
        }

        // Gestion de la sélection dans la grille
        private void dgvUtilisateurs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUtilisateurs.CurrentRow == null || !(dgvUtilisateurs.CurrentRow.DataBoundItem is Utilisateur))
            {
                _selection = null;
                MettreAJourBoutons();
                return;
            }

            Utilisateur utilisateur = (Utilisateur)dgvUtilisateurs.CurrentRow.DataBoundItem;
            _selection = utilisateur;
            txtLogin.Text = utilisateur.LoginUtilisateur;
            cboRole.SelectedItem = utilisateur.RoleUtilisateur;
            chkActif.Checked = utilisateur.Actif;
            txtMotDePasse.Clear(); // Par sécurité, on ne remplit pas le mot de passe
            MettreAJourBoutons();
        }

        // Validation des champs avant ajout/modification
        private bool ChampsValides(bool ajout, out string messageErreur)
        {
            messageErreur = string.Empty;
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                messageErreur = MsgLoginObligatoire;
                return false;
            }
            if (ajout && string.IsNullOrWhiteSpace(txtMotDePasse.Text))
            {
                messageErreur = MsgMdpObligatoire;
                return false;
            }
            return true;
        }

        // Ajout d'un utilisateur
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!ChampsValides(true, out string messageErreur))
            {
                MessageBox.Show(messageErreur);
                return;
            }

            string login = txtLogin.Text.Trim();
            string mdp = txtMotDePasse.Text;
            string role;
            if (cboRole.SelectedItem == null)
                role = "TECHNICIEN";
            else
                role = cboRole.SelectedItem.ToString().Trim();

            bool actif = chkActif.Checked;

            try
            {
                _utilisateurService.AjouterUtilisateur(login, mdp, role, actif);
                RafraichirUtilisateurs();
                MessageBox.Show(MsgSuccesAjout, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicata") || ex.Message.Contains("Duplicate"))
                    MessageBox.Show("Ce login existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurAjout + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Modification d'un utilisateur
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (_selection == null)
            {
                MessageBox.Show(MsgSelectionModifier);
                return;
            }

            if (!ChampsValides(false, out string messageErreur))
            {
                MessageBox.Show(messageErreur);
                return;
            }

            string login = txtLogin.Text.Trim();
            string mdp = txtMotDePasse.Text; // optionnel à la modification

            string role;
            if (cboRole.SelectedItem == null)
                role = "TECHNICIEN";
            else
                role = cboRole.SelectedItem.ToString().Trim();

            bool actif = chkActif.Checked;

            try
            {
                _utilisateurService.ModifierUtilisateur(_selection.IdUtilisateur, login, mdp, role, actif);
                RafraichirUtilisateurs();
                MessageBox.Show(MsgSuccesModification, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicata") || ex.Message.Contains("Duplicate"))
                    MessageBox.Show("Ce login existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurModification + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Suppression d'un utilisateur
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (_selection == null)
            {
                MessageBox.Show(MsgSelectionSupprimer);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Supprimer l'utilisateur '{_selection.LoginUtilisateur}' ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _utilisateurService.SupprimerUtilisateur(_selection.IdUtilisateur);
                RafraichirUtilisateurs();
                MessageBox.Show(MsgSuccesSuppression, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(MsgErreurSuppression + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Vide la sélection et les champs
        private void btnVider_Click(object sender, EventArgs e)
        {
            ReinitialiserFormulaire();
        }

        /// <summary>
        /// Ferme la fenêtre et revient au menu (Form1).
        /// </summary>
        private void btnRetour_Click(object sender, EventArgs e)
        {
            // Fermeture simple : la fenêtre appelante reste ouverte.
            Close();
        }
    }
}
