using System.Drawing;
using M2L_PPE2.Models;
using M2L_PPE2.Services;

namespace M2L_PPE2.Forms
{
    /// <summary>
    /// Fiche d'intégration d'un équipement (5 cases + commentaire).
    /// </summary>
    public partial class IntegrationForm : M2L_PPE2.BaseForm
    {
        // Service métier pour la fiche d'intégration
        private readonly IntegrationService _integrationService = new IntegrationService();
        // Equipement concerné par la fiche
        private readonly Equipement _equipement;

        // Fiche d'intégration chargée
        private Integration? _fiche;

        // Constantes pour les messages d'erreur
        private const string MsgErreurChargementFiche = "Erreur lors du chargement de la fiche :\n";
        private const string MsgErreurEnregistrement = "Erreur lors de l'enregistrement :\n";
        private const string MsgFicheEnregistree = "Fiche enregistrée.";

        // Constructeur du formulaire
        public IntegrationForm(Equipement equipement)
        {
            _equipement = equipement;
            InitializeComponent();

            lblTitreEquipement.Text = $"Équipement : {_equipement.NumeroInventaire} ({_equipement.TypeEquipement}) - Bureau {_equipement.NomBureau}";
        }

        /// <summary>
        /// Événement chargé lors de l'ouverture du formulaire : charge les données de la fiche d'intégration.
        /// </summary>
        private void IntegrationForm_Load(object? sender, EventArgs e)
        {
            ChargerFiche();
            MettreAJourConformite();
        }

        /// <summary>
        /// Charge la fiche d'intégration depuis le service et met à jour l'interface utilisateur.
        /// </summary>
        private void ChargerFiche()
        {
            try
            {
                _fiche = _integrationService.ChargerFicheByEquipement(_equipement.IdEquipement);

                if (_fiche == null)
                    return;

                chkAntivirus.Checked = _fiche.AntivirusInstalle;
                chkAgent.Checked = _fiche.AgentInventaireInstalle;
                chkIpAuto.Checked = _fiche.IpAutoActivee;
                chkSauvegarde.Checked = _fiche.SauvegardeActivee;
                chkMaj.Checked = _fiche.MisesAJourAuto;
                txtCommentaire.Text = _fiche.Commentaire;
            }
            catch (Exception ex)
            {
                MessageBox.Show(MsgErreurChargementFiche + ex.Message);
            }
        }

        /// <summary>
        /// Événement déclenché lors du changement d'un état de case à cocher : met à jour l'indicateur de conformité.
        /// </summary>
        private void AnyCheckChanged(object? sender, EventArgs e)
        {
            MettreAJourConformite();
        }

        /// <summary>
        /// Met à jour le label de conformité en fonction des cases à cocher sélectionnées.
        /// </summary>
        private void MettreAJourConformite()
        {
            Integration ficheCourante = CreerFicheDepuisSaisie();
            bool conforme = _integrationService.EstConforme(ficheCourante);

            if (conforme)
            {
                lblConformite.Text = "Conforme : OUI";
                lblConformite.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblConformite.Text = "Conforme : NON";
                lblConformite.ForeColor = Color.DarkRed;
            }
        }

        /// <summary>
        /// Construit une fiche Integration à partir des champs saisis.
        /// </summary>
        private Integration CreerFicheDepuisSaisie()
        {
            Integration fiche = new Integration();

            if (_fiche == null)
                fiche.IdIntegration = 0;
            else
                fiche.IdIntegration = _fiche.IdIntegration;

            fiche.IdEquipement = _equipement.IdEquipement;
            fiche.AntivirusInstalle = chkAntivirus.Checked;
            fiche.AgentInventaireInstalle = chkAgent.Checked;
            fiche.IpAutoActivee = chkIpAuto.Checked;
            fiche.SauvegardeActivee = chkSauvegarde.Checked;
            fiche.MisesAJourAuto = chkMaj.Checked;
            fiche.Commentaire = txtCommentaire.Text.Trim();

            return fiche;
        }

        /// <summary>
        /// Événement déclenché lors du clic sur le bouton Enregistrer : enregistre les données de la fiche d'intégration.
        /// </summary>
        private void btnEnregistrer_Click(object? sender, EventArgs e)
        {
            Integration fiche = CreerFicheDepuisSaisie();

            try
            {
                _integrationService.EnregistrerFiche(fiche);

                MessageBox.Show(MsgFicheEnregistree, "Intégration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(MsgErreurEnregistrement + ex.Message);
            }
        }

        /// <summary>
        /// Ferme la fiche sans enregistrer de modification.
        /// </summary>
        private void btnFermer_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
