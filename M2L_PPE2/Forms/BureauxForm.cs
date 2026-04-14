using M2L_PPE2.Models;
using M2L_PPE2.Services;

namespace M2L_PPE2.Forms
{
    /// <summary>
    /// Fenêtre CRUD Bureaux.
    /// Particularité BTS : on gère une clé étrangère via une ComboBox (Ligue).
    /// </summary>
    public partial class BureauxForm : M2L_PPE2.BaseForm
    {
        // Service métier pour accéder aux bureaux et ligues
        private readonly BureauService _bureauService = new BureauService();

        // Bureau sélectionné dans la grille
        private Bureau? _selection;
        // Liste des ligues pour la ComboBox
        private List<Ligue> _ligues = new List<Ligue>();

        // Constantes pour les messages d'erreur
        private const string MsgCodeObligatoire = "Le code du bureau est obligatoire.";
        private const string MsgBatimentObligatoire = "Le bâtiment est obligatoire.";
        private const string MsgEtageObligatoire = "L'étage est obligatoire.";
        private const string MsgSalleObligatoire = "Le numéro de salle est obligatoire.";
        private const string MsgLigueObligatoire = "Sélectionne une ligue.";
        private const string MsgErreurChargementLigues = "Erreur lors du chargement des ligues :\n";
        private const string MsgErreurChargementBureaux = "Erreur lors du chargement des bureaux :\n";
        private const string MsgErreurAjout = "Erreur lors de l'ajout :\n";
        private const string MsgErreurModification = "Erreur lors de la modification :\n";
        private const string MsgErreurSuppression = "Erreur lors de la suppression :\n";
        private const string MsgSelectionModifier = "Sélectionne un bureau à modifier.";
        private const string MsgSelectionSupprimer = "Sélectionne un bureau à supprimer.";
        private const string MsgSuccesAjout = "Bureau ajouté avec succès.";
        private const string MsgSuccesModification = "Bureau modifié avec succès.";
        private const string MsgSuccesSuppression = "Bureau supprimé avec succès.";

        // Constructeur du formulaire
        public BureauxForm()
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
        private void BureauxForm_Load(object sender, EventArgs e)
        {
            ChargerLigues();
            RafraichirBureaux();
            txtCode.Focus();
        }

        // Charge les ligues depuis la base
        private void ChargerLigues()
        {
            try
            {
                _ligues = _bureauService.ListerLigues();
                cboLigues.DataSource = null;
                cboLigues.DisplayMember = nameof(Ligue.NomLigue);
                cboLigues.ValueMember = nameof(Ligue.IdLigue);
                cboLigues.DataSource = _ligues;
            }
            catch (Exception ex)
            {
                MessageBox.Show(MsgErreurChargementLigues + ex.Message);
            }
        }

        // Rafraîchit la grille des bureaux
        private void RafraichirBureaux()
        {
            try
            {
                List<Bureau> bureaux = _bureauService.ListerBureaux();
                dgvBureaux.DataSource = null;
                dgvBureaux.AutoGenerateColumns = true;
                dgvBureaux.DataSource = bureaux;
                ConfigurerGrille();
                ReinitialiserFormulaire();
            }
            catch (Exception ex)
            {
                MessageBox.Show(MsgErreurChargementBureaux + ex.Message);
            }
        }

        // Mise en forme de la grille
        private void ConfigurerGrille()
        {
            dgvBureaux.RowHeadersVisible = false;
            dgvBureaux.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvBureaux.Columns.Contains(nameof(Bureau.IdBureau)))
            {
                dgvBureaux.Columns[nameof(Bureau.IdBureau)].HeaderText = "ID";
                dgvBureaux.Columns[nameof(Bureau.IdBureau)].FillWeight = 12;
            }
            if (dgvBureaux.Columns.Contains(nameof(Bureau.CodeBureau)))
                dgvBureaux.Columns[nameof(Bureau.CodeBureau)].HeaderText = "Code";
            if (dgvBureaux.Columns.Contains(nameof(Bureau.Batiment)))
                dgvBureaux.Columns[nameof(Bureau.Batiment)].HeaderText = "Bâtiment";
            if (dgvBureaux.Columns.Contains(nameof(Bureau.Etage)))
                dgvBureaux.Columns[nameof(Bureau.Etage)].HeaderText = "Étage";
            if (dgvBureaux.Columns.Contains(nameof(Bureau.NumeroSalle)))
                dgvBureaux.Columns[nameof(Bureau.NumeroSalle)].HeaderText = "Salle";
            if (dgvBureaux.Columns.Contains(nameof(Bureau.NomLigue)))
                dgvBureaux.Columns[nameof(Bureau.NomLigue)].HeaderText = "Ligue";
            if (dgvBureaux.Columns.Contains(nameof(Bureau.IdLigue)))
                dgvBureaux.Columns[nameof(Bureau.IdLigue)].Visible = false;
            if (dgvBureaux.Columns.Contains(nameof(Bureau.NomBureau)))
                dgvBureaux.Columns[nameof(Bureau.NomBureau)].Visible = false;
        }

        // Réinitialise le formulaire (sélection, champs, ComboBox)
        private void ReinitialiserFormulaire()
        {
            dgvBureaux.ClearSelection();
            _selection = null;
            txtCode.Clear();
            txtBatiment.Clear();
            txtEtage.Clear();
            txtSalle.Clear();
            if (_ligues.Count > 0)
                cboLigues.SelectedIndex = 0;
            MettreAJourBoutons();
        }

        // Gestion de la sélection dans la grille
        private void dgvBureaux_SelectionChanged(object sender, EventArgs e)
        {
            DataGridViewRow? currentRow = dgvBureaux.CurrentRow;
            if (currentRow == null || !(currentRow.DataBoundItem is Bureau))
            {
                _selection = null;
                MettreAJourBoutons();
                return;
            }

            Bureau bureau = (Bureau)currentRow.DataBoundItem;
            _selection = bureau;
            txtCode.Text = bureau.CodeBureau;
            txtBatiment.Text = bureau.Batiment;
            txtEtage.Text = bureau.Etage;
            txtSalle.Text = bureau.NumeroSalle;
            cboLigues.SelectedValue = bureau.IdLigue;
            MettreAJourBoutons();
        }

        // Validation des champs avant ajout/modification
        private bool ChampsValides(out string messageErreur)
        {
            messageErreur = string.Empty;
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                messageErreur = MsgCodeObligatoire;
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtBatiment.Text))
            {
                messageErreur = MsgBatimentObligatoire;
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtEtage.Text))
            {
                messageErreur = MsgEtageObligatoire;
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSalle.Text))
            {
                messageErreur = MsgSalleObligatoire;
                return false;
            }
            if (!(cboLigues.SelectedValue is int))
            {
                messageErreur = MsgLigueObligatoire;
                return false;
            }
            return true;
        }

        // Ajout d'un bureau
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!ChampsValides(out string messageErreur))
            {
                MessageBox.Show(messageErreur);
                return;
            }
            string code = txtCode.Text.Trim();
            string batiment = txtBatiment.Text.Trim();
            string etage = txtEtage.Text.Trim();
            string salle = txtSalle.Text.Trim();
            int idLigue = (int)cboLigues.SelectedValue;
            try
            {
                _bureauService.AjouterBureau(code, batiment, etage, salle, idLigue);
                RafraichirBureaux();
                MessageBox.Show(MsgSuccesAjout, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicata") || ex.Message.Contains("Duplicate"))
                    MessageBox.Show("Ce code de bureau existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurAjout + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Modification d'un bureau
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
            string batiment = txtBatiment.Text.Trim();
            string etage = txtEtage.Text.Trim();
            string salle = txtSalle.Text.Trim();
            int idLigue = (int)cboLigues.SelectedValue;
            try
            {
                _bureauService.ModifierBureau(_selection.IdBureau, code, batiment, etage, salle, idLigue);
                RafraichirBureaux();
                MessageBox.Show(MsgSuccesModification, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicata") || ex.Message.Contains("Duplicate"))
                    MessageBox.Show("Ce code de bureau existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurModification + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Suppression d'un bureau
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (_selection == null)
            {
                MessageBox.Show(MsgSelectionSupprimer);
                return;
            }
            DialogResult confirm = MessageBox.Show(
                $"Supprimer le bureau '{_selection.CodeBureau}' ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes)
                return;
            try
            {
                _bureauService.SupprimerBureau(_selection.IdBureau);
                RafraichirBureaux();
                MessageBox.Show(MsgSuccesSuppression, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Le bureau ne peut pas être supprimé s'il possède encore des équipements (FK)
                if (ex.Message.Contains("Cannot delete") || ex.Message.Contains("Impossible de supprimer"))
                    MessageBox.Show("Impossible de supprimer ce bureau car il possède des équipements.", "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurSuppression + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Vide la sélection et le formulaire
        private void btnVider_Click(object sender, EventArgs e)
        {
            ReinitialiserFormulaire();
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
