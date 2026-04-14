using M2L_PPE2.DataAccess;
using M2L_PPE2.Models;

namespace M2L_PPE2.Services
{
    /// <summary>
    /// Service métier pour la gestion des ligues.
    /// </summary>
    public class LigueService
    {
        private readonly LigueRepository _repository = new LigueRepository();

        /// <summary>
        /// Retourne toutes les ligues.
        /// </summary>
        public List<Ligue> ListerLigues()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Ajoute une ligue.
        /// </summary>
        public void AjouterLigue(string codeLigue, string nomLigue)
        {
            if (string.IsNullOrWhiteSpace(codeLigue))
                throw new ArgumentException("Le code de la ligue est obligatoire.", nameof(codeLigue));

            if (string.IsNullOrWhiteSpace(nomLigue))
                throw new ArgumentException("Le nom de la ligue est obligatoire.", nameof(nomLigue));

            _repository.Insert(codeLigue.Trim().ToUpperInvariant(), nomLigue.Trim());
        }

        /// <summary>
        /// Modifie une ligue.
        /// </summary>
        public void ModifierLigue(int idLigue, string codeLigue, string nomLigue)
        {
            if (idLigue <= 0)
                throw new ArgumentOutOfRangeException(nameof(idLigue), "L'identifiant ligue doit être supérieur à 0.");

            if (string.IsNullOrWhiteSpace(codeLigue))
                throw new ArgumentException("Le code de la ligue est obligatoire.", nameof(codeLigue));

            if (string.IsNullOrWhiteSpace(nomLigue))
                throw new ArgumentException("Le nom de la ligue est obligatoire.", nameof(nomLigue));

            _repository.Update(idLigue, codeLigue.Trim().ToUpperInvariant(), nomLigue.Trim());
        }

        /// <summary>
        /// Supprime une ligue.
        /// </summary>
        public void SupprimerLigue(int idLigue)
        {
            if (idLigue <= 0)
                throw new ArgumentOutOfRangeException(nameof(idLigue), "L'identifiant ligue doit être supérieur à 0.");

            _repository.Delete(idLigue);
        }
    }
}
