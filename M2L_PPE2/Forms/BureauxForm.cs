using M2L_PPE2.Models;
using M2L_PPE2.Repositories;

namespace M2L_PPE2.Forms
{
    /// <summary>
    /// Fenêtre CRUD Bureaux.
    /// Particularité BTS : on gère une clé étrangère via une ComboBox (Ligue).
    /// </summary>
    public partial class BureauxForm : Form
    {
        private readonly BureauRepository _repoBureau = new();
        private readonly LigueRepository _repoLigue = new();

        private Bureau? _selection;
        private List<Ligue> _ligues = new();

        public BureauxForm()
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

        private void BureauxForm_Load(object sender, EventArgs e)
        {
            LoadLigues();
            RefreshGrid();
        }

        private void LoadLigues()
        {
            try
            {
                _ligues = _repoLigue.GetAll();

                cboLigues.DataSource = null;
                cboLigues.DisplayMember = nameof(Ligue.NomLigue);
                cboLigues.ValueMember = nameof(Ligue.IdLigue);
                cboLigues.DataSource = _ligues;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des ligues :\n" + ex.Message);
            }
        }

        private void RefreshGrid()
        {
            try
            {
                var bureaux = _repoBureau.GetAll();
                dgvBureaux.DataSource = null;
                dgvBureaux.AutoGenerateColumns = true;
                dgvBureaux.DataSource = bureaux;

                // Mise en forme lisible
                dgvBureaux.RowHeadersVisible = false;
                dgvBureaux.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgvBureaux.Columns.Contains(nameof(Bureau.IdBureau)))
                {
                    dgvBureaux.Columns[nameof(Bureau.IdBureau)].HeaderText = "ID";
                    dgvBureaux.Columns[nameof(Bureau.IdBureau)].FillWeight = 15;
                }

                if (dgvBureaux.Columns.Contains(nameof(Bureau.NomBureau)))
                    dgvBureaux.Columns[nameof(Bureau.NomBureau)].HeaderText = "Bureau";

                if (dgvBureaux.Columns.Contains(nameof(Bureau.NomLigue)))
                    dgvBureaux.Columns[nameof(Bureau.NomLigue)].HeaderText = "Ligue";

                // Colonne technique (FK) : inutile en affichage
                if (dgvBureaux.Columns.Contains(nameof(Bureau.IdLigue)))
                    dgvBureaux.Columns[nameof(Bureau.IdLigue)].Visible = false;

                dgvBureaux.ClearSelection();
                _selection = null;
                txtNom.Clear();

                if (_ligues.Count > 0)
                    cboLigues.SelectedIndex = 0;

                UpdateButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des bureaux :\n" + ex.Message);
            }
        }

        private void dgvBureaux_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBureaux.CurrentRow?.DataBoundItem is not Bureau b)
            {
                _selection = null;
             UpdateButtons();
                return;
            }

            _selection = b;
            txtNom.Text = b.NomBureau;

            // On positionne la ComboBox sur la ligue du bureau.
            cboLigues.SelectedValue = b.IdLigue;
           UpdateButtons();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            var nom = txtNom.Text.Trim();
            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageBox.Show("Le nom du bureau est obligatoire.");
                return;
            }

            if (cboLigues.SelectedValue is not int idLigue)
            {
                MessageBox.Show("Sélectionne une ligue.");
                return;
            }

            try
            {
                _repoBureau.Insert(nom, idLigue);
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
                MessageBox.Show("Sélectionne un bureau à modifier.");
                return;
            }

            var nom = txtNom.Text.Trim();
            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageBox.Show("Le nom du bureau est obligatoire.");
                return;
            }

            if (cboLigues.SelectedValue is not int idLigue)
            {
                MessageBox.Show("Sélectionne une ligue.");
                return;
            }

            try
            {
                _repoBureau.Update(_selection.IdBureau, nom, idLigue);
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
                MessageBox.Show("Sélectionne un bureau à supprimer.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Supprimer le bureau '{_selection.NomBureau}' ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _repoBureau.Delete(_selection.IdBureau);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression :\n" + ex.Message);
            }
        }

        private void btnVider_Click(object sender, EventArgs e)
        {
            dgvBureaux.ClearSelection();
            _selection = null;
            txtNom.Clear();
            if (_ligues.Count > 0)
                cboLigues.SelectedIndex = 0;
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
