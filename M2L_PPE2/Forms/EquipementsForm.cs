using M2L_PPE2.Models;
using M2L_PPE2.Services;

namespace M2L_PPE2.Forms
{
    /// <summary>
    /// Fenêtre CRUD Equipements (poste / imprimante) avec rattachement à un bureau.
    /// Version simplifiée et commentée pour BTS SIO.
    /// </summary>
    public partial class EquipementsForm : M2L_PPE2.BaseForm
    {
        private const string FiltreTous = "Tous";
        private const string FiltreConformes = "Conformes";
        private const string FiltreNonConformes = "Non conformes";

        // Service métier pour accéder aux équipements et aux bureaux
        private readonly EquipementService _equipementService = new EquipementService();

        // Equipement sélectionné dans la grille
        private Equipement? _selection;
        // Liste des bureaux pour la ComboBox
        private List<Bureau> _bureaux = new List<Bureau>();
        private bool _chargementFiltres;

        // Constantes pour les messages d'erreur
        private const string MsgTypeObligatoire = "Sélectionne le type (POSTE ou IMPRIMANTE).";
        private const string MsgInventaireObligatoire = "Le numéro d'inventaire est obligatoire.";
        private const string MsgBureauObligatoire = "Sélectionne un bureau.";
        private const string MsgStatutObligatoire = "Sélectionne un statut.";
        private const string MsgErreurChargementBureaux = "Erreur lors du chargement des bureaux :\n";
        private const string MsgErreurChargementEquipements = "Erreur lors du chargement des équipements :\n";
        private const string MsgErreurAjout = "Erreur lors de l'ajout :\n";
        private const string MsgErreurModification = "Erreur lors de la modification :\n";
        private const string MsgErreurSuppression = "Erreur lors de la suppression :\n";
        private const string MsgSelectionModifier = "Sélectionne un équipement à modifier.";
        private const string MsgSelectionSupprimer = "Sélectionne un équipement à supprimer.";
        private const string MsgSelectionIntegration = "Sélectionne un équipement pour ouvrir la fiche d'intégration.";
        private const string MsgSuccesAjout = "Équipement ajouté avec succès.";
        private const string MsgSuccesModification = "Équipement modifié avec succès.";
        private const string MsgSuccesSuppression = "Équipement supprimé avec succès.";

        // Constructeur du formulaire
        public EquipementsForm()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
        }

        // Chargement du formulaire
        private void EquipementsForm_Load(object sender, EventArgs e)
        {
            // Alimente les combos Type et Statut (valeurs fixes)
            cboType.Items.AddRange(new string[] { "POSTE", "IMPRIMANTE" });
            cboStatut.Items.AddRange(new string[] { "EN_ATTENTE", "INTEGRE", "NON_CONFORME", "HORS_SERVICE" });
            cboType.SelectedIndex = 0;
            cboStatut.SelectedIndex = 0;

            ChargerBureaux(); // Charge les bureaux pour la ComboBox CRUD
            ChargerFiltres(); // Charge les filtres (ligue / bureau / type / conformité)
            RafraichirEquipements(); // Affiche les équipements
            MettreAJourBoutons(); // Met à jour l'état des boutons
            txtInventaire.Focus();
        }

        // Charge les bureaux depuis la base
        private void ChargerBureaux()
        {
            try
            {
                _bureaux = _equipementService.ListerBureaux();
                cboBureau.DataSource = null;
                cboBureau.DisplayMember = nameof(Bureau.CodeBureau);
                cboBureau.ValueMember = nameof(Bureau.IdBureau);
                cboBureau.DataSource = _bureaux;
            }
            catch (Exception ex)
            {
                MessageBox.Show(MsgErreurChargementBureaux + ex.Message);
            }
        }

        /// <summary>
        /// Initialise les filtres de recherche (type, conformité, ligue, bureau).
        /// </summary>
        private void ChargerFiltres()
        {
            _chargementFiltres = true;

            cboFiltreType.Items.Clear();
            cboFiltreType.Items.Add(FiltreTous);
            cboFiltreType.Items.Add("POSTE");
            cboFiltreType.Items.Add("IMPRIMANTE");
            cboFiltreType.SelectedIndex = 0;

            cboFiltreConformite.Items.Clear();
            cboFiltreConformite.Items.Add(FiltreTous);
            cboFiltreConformite.Items.Add(FiltreConformes);
            cboFiltreConformite.Items.Add(FiltreNonConformes);
            cboFiltreConformite.SelectedIndex = 0;

            cboFiltreLigue.Items.Clear();
            cboFiltreLigue.Items.Add(FiltreTous);

            List<string> nomsLigues = new List<string>();
            foreach (Bureau bureau in _bureaux)
            {
                if (!nomsLigues.Contains(bureau.NomLigue))
                    nomsLigues.Add(bureau.NomLigue);
            }
            nomsLigues.Sort();

            foreach (string nomLigue in nomsLigues)
            {
                cboFiltreLigue.Items.Add(nomLigue);
            }
            cboFiltreLigue.SelectedIndex = 0;

            cboFiltreBureau.DataSource = null;
            List<FiltreBureauItem> itemsBureau = new List<FiltreBureauItem>();
            FiltreBureauItem itemTous = new FiltreBureauItem();
            itemTous.IdBureau = 0;
            itemTous.Libelle = FiltreTous;
            itemsBureau.Add(itemTous);

            List<Bureau> bureauxTries = _bureaux.OrderBy(b => b.CodeBureau).ToList();
            foreach (Bureau bureau in bureauxTries)
            {
                FiltreBureauItem item = new FiltreBureauItem();
                item.IdBureau = bureau.IdBureau;
                item.Libelle = string.IsNullOrWhiteSpace(bureau.CodeBureau) ? bureau.NomBureau : bureau.CodeBureau;
                item.NomLigue = bureau.NomLigue;
                itemsBureau.Add(item);
            }

            cboFiltreBureau.DisplayMember = nameof(FiltreBureauItem.Libelle);
            cboFiltreBureau.ValueMember = nameof(FiltreBureauItem.IdBureau);
            cboFiltreBureau.DataSource = itemsBureau;

            _chargementFiltres = false;
        }

        // Rafraîchit la grille des équipements
        private void RafraichirEquipements()
        {
            try
            {
                string? nomLigue = ObtenirFiltreLigue();
                int? idBureau = ObtenirFiltreBureau();
                string? type = ObtenirFiltreType();
                string? statut = ObtenirFiltreConformite();

                List<Equipement> items = _equipementService.ListerEquipementsFiltres(nomLigue, idBureau, type, statut);
                dgvEquipements.DataSource = null;
                dgvEquipements.AutoGenerateColumns = true;
                dgvEquipements.DataSource = items;

                ConfigurerGrille();
                ReinitialiserFormulaire();
            }
            catch (Exception ex)
            {
                MessageBox.Show(MsgErreurChargementEquipements + ex.Message);
            }
        }

        /// <summary>
        /// Retourne le filtre ligue (null = pas de filtre).
        /// </summary>
        private string? ObtenirFiltreLigue()
        {
            if (!(cboFiltreLigue.SelectedItem is string))
                return null;

            string nom = (string)cboFiltreLigue.SelectedItem;
            if (string.Equals(nom, FiltreTous, StringComparison.OrdinalIgnoreCase))
                return null;

            return nom;
        }

        /// <summary>
        /// Retourne le filtre bureau (null = pas de filtre).
        /// </summary>
        private int? ObtenirFiltreBureau()
        {
            if (cboFiltreBureau.SelectedValue is int)
            {
                int id = (int)cboFiltreBureau.SelectedValue;
                if (id > 0)
                    return id;
            }

            return null;
        }

        /// <summary>
        /// Retourne le filtre type (null = pas de filtre).
        /// </summary>
        private string? ObtenirFiltreType()
        {
            if (!(cboFiltreType.SelectedItem is string))
                return null;

            string type = (string)cboFiltreType.SelectedItem;
            if (string.Equals(type, FiltreTous, StringComparison.OrdinalIgnoreCase))
                return null;

            return type;
        }

        /// <summary>
        /// Retourne le filtre conformité sous forme de statut équipement.
        /// </summary>
        private string? ObtenirFiltreConformite()
        {
            if (!(cboFiltreConformite.SelectedItem is string))
                return null;

            string conformite = (string)cboFiltreConformite.SelectedItem;
            if (string.Equals(conformite, FiltreTous, StringComparison.OrdinalIgnoreCase))
                return null;

            if (conformite == FiltreConformes)
                return "INTEGRE";

            if (conformite == FiltreNonConformes)
                return "NON_CONFORME";

            return null;
        }

        // Mise en forme de la grille : masque les colonnes techniques et renomme les en-têtes
        private void ConfigurerGrille()
        {
            dgvEquipements.RowHeadersVisible = false;
            dgvEquipements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Masquer les colonnes techniques (non utiles pour l'utilisateur)
            if (dgvEquipements.Columns.Contains(nameof(Equipement.IdEquipement)))
                dgvEquipements.Columns[nameof(Equipement.IdEquipement)].Visible = false;
            if (dgvEquipements.Columns.Contains(nameof(Equipement.IdBureau)))
                dgvEquipements.Columns[nameof(Equipement.IdBureau)].Visible = false;

            // Renommer les en-têtes de colonnes pour un affichage lisible
            if (dgvEquipements.Columns.Contains(nameof(Equipement.TypeEquipement)))
                dgvEquipements.Columns[nameof(Equipement.TypeEquipement)].HeaderText = "Type";
            if (dgvEquipements.Columns.Contains(nameof(Equipement.NumeroInventaire)))
                dgvEquipements.Columns[nameof(Equipement.NumeroInventaire)].HeaderText = "Inventaire";
            if (dgvEquipements.Columns.Contains(nameof(Equipement.Marque)))
                dgvEquipements.Columns[nameof(Equipement.Marque)].HeaderText = "Marque";
            if (dgvEquipements.Columns.Contains(nameof(Equipement.Modele)))
                dgvEquipements.Columns[nameof(Equipement.Modele)].HeaderText = "Modèle";
            if (dgvEquipements.Columns.Contains(nameof(Equipement.NumeroSerie)))
                dgvEquipements.Columns[nameof(Equipement.NumeroSerie)].HeaderText = "N° série";
            if (dgvEquipements.Columns.Contains(nameof(Equipement.NumeroPrise)))
                dgvEquipements.Columns[nameof(Equipement.NumeroPrise)].HeaderText = "N° prise";
            if (dgvEquipements.Columns.Contains(nameof(Equipement.NomReseau)))
                dgvEquipements.Columns[nameof(Equipement.NomReseau)].HeaderText = "Nom réseau";
            if (dgvEquipements.Columns.Contains(nameof(Equipement.Statut)))
                dgvEquipements.Columns[nameof(Equipement.Statut)].HeaderText = "Statut";
            if (dgvEquipements.Columns.Contains(nameof(Equipement.NomBureau)))
                dgvEquipements.Columns[nameof(Equipement.NomBureau)].HeaderText = "Bureau";
            if (dgvEquipements.Columns.Contains(nameof(Equipement.NomLigue)))
                dgvEquipements.Columns[nameof(Equipement.NomLigue)].HeaderText = "Ligue";
        }

        // Réinitialise la sélection et vide les champs du formulaire
        private void ReinitialiserFormulaire()
        {
            dgvEquipements.ClearSelection();
            _selection = null;
            ViderChamps();
            MettreAJourBoutons();
        }

        // Gestion de la sélection dans la grille
        private void dgvEquipements_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEquipements.CurrentRow == null || !(dgvEquipements.CurrentRow.DataBoundItem is Equipement))
            {
                _selection = null;
                MettreAJourBoutons();
                return;
            }

            Equipement eq = (Equipement)dgvEquipements.CurrentRow.DataBoundItem;
            _selection = eq;
            cboType.SelectedItem = eq.TypeEquipement;
            txtInventaire.Text = eq.NumeroInventaire;
            txtMarque.Text = eq.Marque;
            txtModele.Text = eq.Modele;
            txtSerie.Text = eq.NumeroSerie;
            txtPrise.Text = eq.NumeroPrise;
            txtReseau.Text = eq.NomReseau;
            cboStatut.SelectedItem = eq.Statut;
            cboBureau.SelectedValue = eq.IdBureau;

            MettreAJourBoutons();
        }

        private bool ChampsValides(out string messageErreur)
        {
            messageErreur = string.Empty;
            if (cboType.SelectedItem == null)
            {
                messageErreur = MsgTypeObligatoire;
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtInventaire.Text))
            {
                messageErreur = MsgInventaireObligatoire;
                return false;
            }
            if (!(cboBureau.SelectedValue is int))
            {
                messageErreur = MsgBureauObligatoire;
                return false;
            }
            if (cboStatut.SelectedItem == null)
            {
                messageErreur = MsgStatutObligatoire;
                return false;
            }
            return true;
        }

        // Ajout d'un équipement
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (!ChampsValides(out string messageErreur))
            {
                MessageBox.Show(messageErreur);
                return;
            }

            Equipement eq = ConstruireEquipementDepuisFormulaire();

            try
            {
                _equipementService.AjouterEquipement(eq);
                RafraichirEquipements();
                MessageBox.Show(MsgSuccesAjout, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicata") || ex.Message.Contains("Duplicate"))
                    MessageBox.Show("Ce numéro d'inventaire existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurAjout + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Modification d'un équipement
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

            Equipement eq = ConstruireEquipementDepuisFormulaire();
            eq.IdEquipement = _selection.IdEquipement;

            try
            {
                _equipementService.ModifierEquipement(eq);
                RafraichirEquipements();
                MessageBox.Show(MsgSuccesModification, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Duplicata") || ex.Message.Contains("Duplicate"))
                    MessageBox.Show("Ce numéro d'inventaire existe déjà.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurModification + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Suppression d'un équipement
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (_selection == null)
            {
                MessageBox.Show(MsgSelectionSupprimer);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Supprimer l'équipement '{_selection.NumeroInventaire}' ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                _equipementService.SupprimerEquipement(_selection.IdEquipement);
                RafraichirEquipements();
                MessageBox.Show(MsgSuccesSuppression, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // L'équipement ne peut pas être supprimé s'il possède une fiche d'intégration (FK)
                if (ex.Message.Contains("Cannot delete") || ex.Message.Contains("Impossible de supprimer"))
                    MessageBox.Show("Impossible de supprimer cet équipement car il possède une fiche d'intégration.", "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(MsgErreurSuppression + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Vide la sélection et le formulaire
        private void btnVider_Click(object sender, EventArgs e)
        {
            ReinitialiserFormulaire();
        }

        // Ouvre la fiche d'intégration pour l'équipement sélectionné
        private void btnIntegration_Click(object sender, EventArgs e)
        {
            if (_selection == null)
            {
                MessageBox.Show(MsgSelectionIntegration);
                return;
            }

            IntegrationForm f = new IntegrationForm(_selection);
            f.ShowDialog(this);
            RafraichirEquipements();
        }

        private void cboFiltreLigue_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_chargementFiltres)
                return;

            RafraichirEquipements();
        }

        private void cboFiltreBureau_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_chargementFiltres)
                return;

            RafraichirEquipements();
        }

        private void cboFiltreType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_chargementFiltres)
                return;

            RafraichirEquipements();
        }

        private void cboFiltreConformite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_chargementFiltres)
                return;

            RafraichirEquipements();
        }

        /// <summary>
        /// Réinitialise tous les filtres puis recharge la liste.
        /// </summary>
        private void btnReinitialiserFiltres_Click(object sender, EventArgs e)
        {
            _chargementFiltres = true;
            if (cboFiltreLigue.Items.Count > 0)
                cboFiltreLigue.SelectedIndex = 0;
            if (cboFiltreBureau.Items.Count > 0)
                cboFiltreBureau.SelectedIndex = 0;
            if (cboFiltreType.Items.Count > 0)
                cboFiltreType.SelectedIndex = 0;
            if (cboFiltreConformite.Items.Count > 0)
                cboFiltreConformite.SelectedIndex = 0;
            _chargementFiltres = false;

            RafraichirEquipements();
        }

        // Construit un objet Equipement à partir des données saisies dans le formulaire
        private Equipement ConstruireEquipementDepuisFormulaire()
        {
            Equipement equipement = new Equipement();

            if (cboType.SelectedItem == null)
                equipement.TypeEquipement = string.Empty;
            else
                equipement.TypeEquipement = cboType.SelectedItem.ToString();

            equipement.NumeroInventaire = txtInventaire.Text.Trim();
            equipement.Marque = txtMarque.Text.Trim();
            equipement.Modele = txtModele.Text.Trim();
            equipement.NumeroSerie = txtSerie.Text.Trim();
            equipement.NumeroPrise = txtPrise.Text.Trim();
            equipement.NomReseau = txtReseau.Text.Trim();

            if (cboStatut.SelectedItem == null)
                equipement.Statut = string.Empty;
            else
                equipement.Statut = cboStatut.SelectedItem.ToString();

            if (cboBureau.SelectedValue is int)
                equipement.IdBureau = (int)cboBureau.SelectedValue;
            else
                equipement.IdBureau = 0;

            return equipement;
        }

        // Vide les champs de saisie du formulaire
        private void ViderChamps()
        {
            txtInventaire.Clear();
            txtMarque.Clear();
            txtModele.Clear();
            txtSerie.Clear();
            txtPrise.Clear();
            txtReseau.Clear();
            if (cboType.Items.Count > 0) cboType.SelectedIndex = 0;
            if (cboStatut.Items.Count > 0) cboStatut.SelectedIndex = 0;
            if (cboBureau.Items.Count > 0) cboBureau.SelectedIndex = 0;
        }

        // Active/désactive les boutons Modifier, Supprimer et Intégration selon la sélection
        private void MettreAJourBoutons()
        {
            btnModifier.Enabled = _selection != null;
            btnSupprimer.Enabled = _selection != null;
            btnIntegration.Enabled = _selection != null;
        }

        /// <summary>
        /// Ferme la fenêtre et revient à la fenêtre appelante.
        /// </summary>
        private void btnRetour_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Classe interne utilisée pour remplir la ComboBox de filtre par bureau.
        /// Contient l'ID du bureau, son libellé d'affichage et la ligue associée.
        /// </summary>
        private class FiltreBureauItem
        {
            public int IdBureau { get; set; }
            public string Libelle { get; set; } = string.Empty;
            public string NomLigue { get; set; } = string.Empty;
        }
    }
}
