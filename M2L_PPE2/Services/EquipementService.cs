using M2L_PPE2.DataAccess;
using M2L_PPE2.Models;

namespace M2L_PPE2.Services
{
    /// <summary>
    /// Service métier pour la gestion des équipements.
    /// </summary>
    public class EquipementService
    {
        private readonly EquipementRepository _equipementRepository = new EquipementRepository();
        private readonly BureauRepository _bureauRepository = new BureauRepository();

        /// <summary>
        /// Retourne la liste des équipements.
        /// </summary>
        public List<Equipement> ListerEquipements()
        {
            return _equipementRepository.GetAll();
        }

        /// <summary>
        /// Retourne la liste des équipements filtrés (ligue, bureau, type, statut).
        /// </summary>
        public List<Equipement> ListerEquipementsFiltres(string? nomLigue, int? idBureau, string? typeEquipement, string? statut)
        {
            return _equipementRepository.GetByFilters(nomLigue, idBureau, typeEquipement, statut);
        }

        /// <summary>
        /// Retourne la liste des bureaux (pour alimenter la ComboBox).
        /// </summary>
        public List<Bureau> ListerBureaux()
        {
            return _bureauRepository.GetAll();
        }

        /// <summary>
        /// Ajoute un équipement.
        /// </summary>
        public void AjouterEquipement(Equipement equipement)
        {
            if (equipement == null)
                throw new ArgumentNullException(nameof(equipement));

            ValiderEquipement(equipement, false);
            _equipementRepository.Insert(equipement);
        }

        /// <summary>
        /// Modifie un équipement.
        /// </summary>
        public void ModifierEquipement(Equipement equipement)
        {
            if (equipement == null)
                throw new ArgumentNullException(nameof(equipement));

            ValiderEquipement(equipement, true);
            _equipementRepository.Update(equipement);
        }

        /// <summary>
        /// Supprime un équipement.
        /// </summary>
        public void SupprimerEquipement(int idEquipement)
        {
            if (idEquipement <= 0)
                throw new ArgumentOutOfRangeException(nameof(idEquipement), "L'identifiant équipement doit être supérieur à 0.");

            _equipementRepository.Delete(idEquipement);
        }

        /// <summary>
        /// Vérifie les règles métier minimales avant enregistrement.
        /// </summary>
        private static void ValiderEquipement(Equipement equipement, bool avecId)
        {
            if (avecId && equipement.IdEquipement <= 0)
                throw new ArgumentOutOfRangeException(nameof(equipement.IdEquipement), "L'identifiant équipement doit être supérieur à 0.");

            if (string.IsNullOrWhiteSpace(equipement.TypeEquipement))
                throw new ArgumentException("Le type d'équipement est obligatoire.", nameof(equipement.TypeEquipement));

            if (string.IsNullOrWhiteSpace(equipement.NumeroInventaire))
                throw new ArgumentException("Le numéro d'inventaire est obligatoire.", nameof(equipement.NumeroInventaire));

            if (string.IsNullOrWhiteSpace(equipement.Statut))
                throw new ArgumentException("Le statut est obligatoire.", nameof(equipement.Statut));

            if (equipement.IdBureau <= 0)
                throw new ArgumentOutOfRangeException(nameof(equipement.IdBureau), "L'identifiant bureau doit être supérieur à 0.");
        }
    }
}
