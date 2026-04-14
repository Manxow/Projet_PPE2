using M2L_PPE2.DataAccess;
using M2L_PPE2.Models;

namespace M2L_PPE2.Services
{
    /// <summary>
    /// Service métier pour la fiche d'intégration.
    /// Rôle : appliquer les règles métier puis appeler le DataAccess.
    /// </summary>
    public class IntegrationService
    {
        private readonly IntegrationRepository _integrationRepository = new IntegrationRepository();
        private readonly EquipementRepository _equipementRepository = new EquipementRepository();

        /// <summary>
        /// Charge la fiche d'intégration associée à un équipement.
        /// </summary>
        public Integration? ChargerFicheByEquipement(int idEquipement)
        {
            if (idEquipement <= 0)
                throw new ArgumentOutOfRangeException(nameof(idEquipement), "L'identifiant équipement doit être supérieur à 0.");

            return _integrationRepository.GetByEquipement(idEquipement);
        }

        /// <summary>
        /// Vérifie la conformité d'une fiche.
        /// </summary>
        public bool EstConforme(Integration fiche)
        {
            if (fiche == null)
                throw new ArgumentNullException(nameof(fiche));

            return fiche.Conforme;
        }

        /// <summary>
        /// Enregistre la fiche puis met à jour le statut de l'équipement.
        /// </summary>
        public void EnregistrerFiche(Integration fiche)
        {
            if (fiche == null)
                throw new ArgumentNullException(nameof(fiche));

            if (fiche.IdEquipement <= 0)
                throw new ArgumentOutOfRangeException(nameof(fiche.IdEquipement), "L'identifiant équipement doit être supérieur à 0.");

            _integrationRepository.Upsert(fiche);

            string nouveauStatut;
            if (fiche.Conforme)
                nouveauStatut = "INTEGRE";
            else
                nouveauStatut = "NON_CONFORME";

            _equipementRepository.UpdateStatut(fiche.IdEquipement, nouveauStatut);
        }
    }
}
