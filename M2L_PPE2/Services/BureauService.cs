using M2L_PPE2.DataAccess;
using M2L_PPE2.Models;

namespace M2L_PPE2.Services
{
    /// <summary>
    /// Service métier pour la gestion des bureaux.
    /// </summary>
    public class BureauService
    {
        private readonly BureauRepository _bureauRepository = new BureauRepository();
        private readonly LigueRepository _ligueRepository = new LigueRepository();

        /// <summary>
        /// Retourne la liste des bureaux.
        /// </summary>
        public List<Bureau> ListerBureaux()
        {
            return _bureauRepository.GetAll();
        }

        /// <summary>
        /// Retourne la liste des ligues (pour alimenter la ComboBox).
        /// </summary>
        public List<Ligue> ListerLigues()
        {
            return _ligueRepository.GetAll();
        }

        /// <summary>
        /// Ajoute un bureau.
        /// </summary>
        public void AjouterBureau(string codeBureau, string batiment, string etage, string numeroSalle, int idLigue)
        {
            if (string.IsNullOrWhiteSpace(codeBureau))
                throw new ArgumentException("Le code du bureau est obligatoire.", nameof(codeBureau));

            if (string.IsNullOrWhiteSpace(batiment))
                throw new ArgumentException("Le bâtiment est obligatoire.", nameof(batiment));

            if (string.IsNullOrWhiteSpace(etage))
                throw new ArgumentException("L'étage est obligatoire.", nameof(etage));

            if (string.IsNullOrWhiteSpace(numeroSalle))
                throw new ArgumentException("Le numéro de salle est obligatoire.", nameof(numeroSalle));

            if (idLigue <= 0)
                throw new ArgumentOutOfRangeException(nameof(idLigue), "L'identifiant ligue doit être supérieur à 0.");

            _bureauRepository.Insert(codeBureau.Trim().ToUpperInvariant(), batiment.Trim(), etage.Trim(), numeroSalle.Trim(), idLigue);
        }

        /// <summary>
        /// Modifie un bureau.
        /// </summary>
        public void ModifierBureau(int idBureau, string codeBureau, string batiment, string etage, string numeroSalle, int idLigue)
        {
            if (idBureau <= 0)
                throw new ArgumentOutOfRangeException(nameof(idBureau), "L'identifiant bureau doit être supérieur à 0.");

            if (string.IsNullOrWhiteSpace(codeBureau))
                throw new ArgumentException("Le code du bureau est obligatoire.", nameof(codeBureau));

            if (string.IsNullOrWhiteSpace(batiment))
                throw new ArgumentException("Le bâtiment est obligatoire.", nameof(batiment));

            if (string.IsNullOrWhiteSpace(etage))
                throw new ArgumentException("L'étage est obligatoire.", nameof(etage));

            if (string.IsNullOrWhiteSpace(numeroSalle))
                throw new ArgumentException("Le numéro de salle est obligatoire.", nameof(numeroSalle));

            if (idLigue <= 0)
                throw new ArgumentOutOfRangeException(nameof(idLigue), "L'identifiant ligue doit être supérieur à 0.");

            _bureauRepository.Update(idBureau, codeBureau.Trim().ToUpperInvariant(), batiment.Trim(), etage.Trim(), numeroSalle.Trim(), idLigue);
        }

        /// <summary>
        /// Supprime un bureau.
        /// </summary>
        public void SupprimerBureau(int idBureau)
        {
            if (idBureau <= 0)
                throw new ArgumentOutOfRangeException(nameof(idBureau), "L'identifiant bureau doit être supérieur à 0.");

            _bureauRepository.Delete(idBureau);
        }
    }
}
