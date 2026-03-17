using M2L_PPE2.Models;
using M2L_PPE2.Repositories;

namespace M2L_PPE2.Forms
{
    /// <summary>
    /// Fenêtre CRUD Utilisateurs (version simple BTS).
    /// </summary>
    public partial class UtilisateursForm : Form
    {
        private readonly UtilisateurRepository _repo = new();
        private Utilisateur? _selection;

        public UtilisateursForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;

            // On propose 2 rôles simples (comme dans ta table).
            cboRole.Items.Add("ADMIN");
            cboRole.Items.Add("TECHNICIEN");
            cboRole.SelectedIndex = 1;

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            btnModifier.Enabled = _selection is not null;
            btnSupprimer.Enabled = _selection is not null;
        }

        private void UtilisateursForm_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            var utilisateurs = _repo.GetAll();

            dgvUtilisateurs.DataSource = null;
            dgvUtilisateurs.AutoGenerateColumns = true;
            dgvUtilisateurs.DataSource = utilisateurs;

            // Mise en forme simple et lisible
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

            // Pour l'écran : éviter d'afficher le hash de mot de passe.
            if (dgvUtilisateurs.Columns.Contains("MotDePasseHash"))
                dgvUtilisateurs.Columns["MotDePasseHash"].Visible = false;

            dgvUtilisateurs.ClearSelection();
            _selection = null;

            txtLogin.Clear();
            txtMotDePasse.Clear();
            cboRole.SelectedIndex = 1;
            chkActif.Checked = true;
           UpdateButtons();
        }

        private void dgvUtilisateurs_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUtilisateurs.CurrentRow?.DataBoundItem is not Utilisateur u)
            {
                _selection = null;
             UpdateButtons();
                return;
            }

            _selection = u;
            txtLogin.Text = u.LoginUtilisateur;
            cboRole.SelectedItem = u.RoleUtilisateur;
            chkActif.Checked = u.Actif;

            // Par sécurité et pour éviter la confusion : on ne remplit pas le mot de passe.
            txtMotDePasse.Clear();
           UpdateButtons();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            var login = txtLogin.Text.Trim();
            var mdp = txtMotDePasse.Text;
            var role = (cboRole.SelectedItem?.ToString() ?? "TECHNICIEN").Trim();
            var actif = chkActif.Checked;

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Le login est obligatoire.");
                return;
            }

            if (string.IsNullOrWhiteSpace(mdp))
            {
                MessageBox.Show("Le mot de passe est obligatoire à l'ajout.");
                return;
            }

            try
            {
                _repo.Insert(login, mdp, role, actif);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout :\n" + ex.Message);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (_selection is null)
            {
                MessageBox.Show("Sélectionne un utilisateur à modifier.");
                return;
            }

            var login = txtLogin.Text.Trim();
            var mdp = txtMotDePasse.Text; // optionnel à la modification
            var role = (cboRole.SelectedItem?.ToString() ?? "TECHNICIEN").Trim();
            var actif = chkActif.Checked;

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Le login est obligatoire.");
                return;
            }

            try
            {
                _repo.Update(_selection.IdUtilisateur, login, mdp, role, actif);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification :\n" + ex.Message);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (_selection is null)
            {
                MessageBox.Show("Sélectionne un utilisateur à supprimer.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Supprimer l'utilisateur '{_selection.LoginUtilisateur}' ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _repo.Delete(_selection.IdUtilisateur);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression :\n" + ex.Message);
            }
        }

        private void btnVider_Click(object sender, EventArgs e)
        {
            dgvUtilisateurs.ClearSelection();
            _selection = null;
            txtLogin.Clear();
            txtMotDePasse.Clear();
            cboRole.SelectedIndex = 1;
            chkActif.Checked = true;
           UpdateButtons();
        }

        /// <summary>
        /// Ferme la fenêtre et revient au menu (Form1).
        /// </summary>
        private void btnRetour_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
