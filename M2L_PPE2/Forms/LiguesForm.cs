using M2L_PPE2.Models;
using M2L_PPE2.Repositories;

namespace M2L_PPE2.Forms
{
    /// <summary>
    /// Fenêtre CRUD Ligues (version simple BTS).
    /// </summary>
    public partial class LiguesForm : Form
    {
        private readonly LigueRepository _repo = new();
        private Ligue? _selection;

        public LiguesForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            btnModifier.Enabled = _selection is not null;
            btnSupprimer.Enabled = _selection is not null;
        }

        private void LiguesForm_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            var ligues = _repo.GetAll();

            dgvLigues.DataSource = null;
            dgvLigues.AutoGenerateColumns = true;
            dgvLigues.DataSource = ligues;

            // Mise en forme simple et lisible (attendu BTS)
            dgvLigues.RowHeadersVisible = false;
            dgvLigues.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvLigues.Columns.Contains(nameof(Ligue.IdLigue)))
            {
                dgvLigues.Columns[nameof(Ligue.IdLigue)].HeaderText = "ID";
                dgvLigues.Columns[nameof(Ligue.IdLigue)].FillWeight = 25;
            }

            if (dgvLigues.Columns.Contains(nameof(Ligue.NomLigue)))
                dgvLigues.Columns[nameof(Ligue.NomLigue)].HeaderText = "Nom";

            dgvLigues.ClearSelection();
            _selection = null;
            txtNom.Clear();
           UpdateButtons();
        }

        private void dgvLigues_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLigues.CurrentRow?.DataBoundItem is not Ligue ligue)
            {
                _selection = null;
             UpdateButtons();
                return;
            }

            _selection = ligue;
            txtNom.Text = ligue.NomLigue;
           UpdateButtons();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            var nom = txtNom.Text.Trim();
            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageBox.Show("Le nom de la ligue est obligatoire.");
                return;
            }

            try
            {
                _repo.Insert(nom);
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
                MessageBox.Show("Sélectionne une ligue à modifier.");
                return;
            }

            var nom = txtNom.Text.Trim();
            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageBox.Show("Le nom de la ligue est obligatoire.");
                return;
            }

            try
            {
                _repo.Update(_selection.IdLigue, nom);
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
                MessageBox.Show("Sélectionne une ligue à supprimer.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Supprimer la ligue '{_selection.NomLigue}' ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _repo.Delete(_selection.IdLigue);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression :\n" + ex.Message);
            }
        }

        private void btnVider_Click(object sender, EventArgs e)
        {
            dgvLigues.ClearSelection();
            _selection = null;
            txtNom.Clear();
           UpdateButtons();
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
