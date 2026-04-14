using M2L_PPE2.Models;
using M2L_PPE2.Services;

namespace M2L_PPE2.Forms
{
    /// <summary>
    /// Fenêtre CRUD Ligues (version simple BTS).
    /// </summary>
    public partial class LiguesForm : M2L_PPE2.BaseForm
    {
        // Service métier pour accéder aux ligues
        private readonly LigueService _ligueService = new LigueService();
        // Ligue sélectionnée dans la grille
        private Ligue? _selection;

        // Constantes pour les messages d'erreur
        private const string MsgCodeObligatoire = "Le code de la ligue est obligatoire.";
        private const string MsgNomObligatoire = "Le nom de la ligue est obligatoire.";
        private const string MsgErreurAjout = "Erreur lors de l'ajout :\n";
        private const string MsgErreurModification = "Erreur lors de la modification :\n";
        private const string MsgErreurSuppression = "Erreur lors de la suppression :\n";
        private const string MsgSelectionModifier = "Sélectionne une ligue à modifier.";
        private const string MsgSelectionSupprimer = "Sélectionne une ligue à supprimer.";
        private const string MsgSuccesAjout = "Ligue ajoutée avec succès.";
        private const string MsgSuccesModification = "Ligue modifiée avec succès.";
        private const string MsgSuccesSuppression = "Ligue supprimée avec succès.";

        // Constructeur du formulaire
        public LiguesForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
            MettreAJourBoutons(); // Met à jour l'état des boutons
        }

        // Active/désactive les boutons Modifier et Supprimer selon la sélection
        private void MettreAJourBoutons()
        {
            btnModifier.Enabled = _selection != null;
            btnSupprimer.Enabled = _selection != null;
        }

        // Chargement du formulaire
        private void LiguesForm_Load(object sender, EventArgs e)
        {
            RafraichirLigues();
            txtCode.Focus();
        }

        // Rafraîchit la grille des ligues
        private void RafraichirLigues()
        {
            List<Ligue> ligues = _ligueService.ListerLigues();
            dgvLigues.DataSource = null;
            dgvLigues.AutoGenerateColumns = true;
            dgvLigues.DataSource = ligues;
            ConfigurerGrille();
            ReinitialiserFormulaire();
        }

        // Mise en forme de la grille
        private void ConfigurerGrille()
        {
            dgvLigues.RowHeadersVisible = false;
            dgvLigues.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvLigues.Columns.Contains(nameof(Ligue.IdLigue)))
            {
                dgvLigues.Columns[nameof(Ligue.IdLigue)].HeaderText = "ID";
                dgvLigues.Columns[nameof(Ligue.IdLigue)].FillWeight = 20;
            }
            if (dgvLigues.Columns.Contains(nameof(Ligue.CodeLigue)))
            {
                dgvLigues.Columns[nameof(Ligue.CodeLigue)].HeaderText = "Code";
                dgvLigues.Columns[nameof(Ligue.CodeLigue)].FillWeight = 30;
            }
            if (dgvLigues.Columns.Contains(nameof(Ligue.NomLigue)))
                dgvLigues.Columns[nameof(Ligue.NomLigue)].HeaderText = "Nom";
        }

        // Réinitialise le formulaire (sélection, champs)
        private void ReinitialiserFormulaire()
        {
            dgvLigues.ClearSelection();
            _selection = null;
            txtCode.Clear();
            txtNom.Clear();
            MettreAJourBoutons();
        }

        // Gestion de la sélection dans la grille
        private void dgvLigues_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLigues.CurrentRow == null || !(dgvLigues.CurrentRow.DataBoundItem is Ligue))
            {
                _selection = null;
                MettreAJourBoutons();
                return;
            }

            Ligue ligue = (Ligue)dgvLigues.CurrentRow.DataBoundItem;
            _selection = ligue;
            txtCode.Text = ligue.CodeLigue;
            txtNom.Text = ligue.NomLigue;
            MettreAJourBoutons();
        }

        // Validation des champs
        private bool ChampsValides(out string messageErreur)
        {
            messageErreur = string.Empty;
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                messageErreur = MsgCodeObligatoire;
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                messageErreur = MsgNomObligatoire;
                return false;
            }
            return true;
        }

        // Ajout d'une ligue
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!ChampsValides(out string messageErreur))
            {
                MessageBox.Show(messageErreur);
                return;
            }
            string code = txtCode.Text.Trim();
            string nom = txtNom.Text.Trim();
            try
            {
                _ligueService.AjouterLigue(code, nom);
                RafraichirLigues();
                MessageBox.Show(MsgSuccesAjout, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Si MySQL signale un doublon de nom ou de code, on affiche un message clair
                if (ex.Message.Contains("Duplicata") || ex.Message.Contains("Duplicate"))
                    MessageBox.Show("Ce code ou ce nom de ligue existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurAjout + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Modification d'une ligue
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (_selection == null)
            {
                MessageBox.Show(MsgSelectionModifier);
                return;
            }
            if (!ChampsValides(out string messageErreur))
            {
                MessageBox.Show(messageErreur);
                return;
            }
            string code = txtCode.Text.Trim();
            string nom = txtNom.Text.Trim();
            try
            {
                _ligueService.ModifierLigue(_selection.IdLigue, code, nom);
                RafraichirLigues();
                MessageBox.Show(MsgSuccesModification, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicata") || ex.Message.Contains("Duplicate"))
                    MessageBox.Show("Ce code ou ce nom de ligue existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurModification + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Suppression d'une ligue
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (_selection == null)
            {
                MessageBox.Show(MsgSelectionSupprimer);
                return;
            }
            DialogResult confirm = MessageBox.Show(
                $"Supprimer la ligue '{_selection.NomLigue}' ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
                return;
            try
            {
                _ligueService.SupprimerLigue(_selection.IdLigue);
                RafraichirLigues();
                MessageBox.Show(MsgSuccesSuppression, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // La ligue ne peut pas être supprimée si elle possède encore des bureaux (FK)
                if (ex.Message.Contains("Cannot delete") || ex.Message.Contains("Impossible de supprimer"))
                    MessageBox.Show("Impossible de supprimer cette ligue car elle possède des bureaux.", "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurSuppression + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Vide la sélection et les champs
        private void btnVider_Click(object sender, EventArgs e)
        {
            ReinitialiserFormulaire();
        }

        /// <summary>
        /// Ferme la fenêtre et revient au menu (Form1) qui l'a ouverte.
        /// </summary>
        private void btnRetour_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
