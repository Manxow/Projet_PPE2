using M2L_PPE2.DataAccess;
using M2L_PPE2.Models;

namespace M2L_PPE2.Services
{
    /// <summary>
    /// Service métier pour les utilisateurs (authentification + gestion CRUD).
    /// </summary>
    public class UtilisateurService
    {
        private readonly UtilisateurRepository _repository = new();

        /// <summary>
        /// Retourne la liste des utilisateurs.
        /// </summary>
        public List<Utilisateur> ListerUtilisateurs()
        {
            return _repository.GetAll();
        }

        /// <summary>
        /// Vérifie les identifiants de connexion.
        /// </summary>
        public Utilisateur? Authentifier(string login, string motDePasse)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("Le login est obligatoire.", nameof(login));

            if (string.IsNullOrWhiteSpace(motDePasse))
                throw new ArgumentException("Le mot de passe est obligatoire.", nameof(motDePasse));

            return _repository.Authenticate(login.Trim(), motDePasse);
        }

        /// <summary>
        /// Ajoute un utilisateur.
        /// </summary>
        public void AjouterUtilisateur(string login, string motDePasse, string role, bool actif)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("Le login est obligatoire.", nameof(login));

            if (string.IsNullOrWhiteSpace(motDePasse))
                throw new ArgumentException("Le mot de passe est obligatoire.", nameof(motDePasse));

            string roleNormalise = NormaliserRole(role);
            _repository.Insert(login.Trim(), motDePasse, roleNormalise, actif);
        }

        /// <summary>
        /// Modifie un utilisateur.
        /// </summary>
        public void ModifierUtilisateur(int idUtilisateur, string login, string? motDePasse, string role, bool actif)
        {
            if (idUtilisateur <= 0)
                throw new ArgumentOutOfRangeException(nameof(idUtilisateur), "L'identifiant utilisateur doit être supérieur à 0.");

            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("Le login est obligatoire.", nameof(login));

            string roleNormalise = NormaliserRole(role);
            string? motDePasseNettoye = string.IsNullOrWhiteSpace(motDePasse) ? null : motDePasse;

            _repository.Update(idUtilisateur, login.Trim(), motDePasseNettoye, roleNormalise, actif);
        }

        /// <summary>
        /// Supprime un utilisateur.
        /// </summary>
        public void SupprimerUtilisateur(int idUtilisateur)
        {
            if (idUtilisateur <= 0)
                throw new ArgumentOutOfRangeException(nameof(idUtilisateur), "L'identifiant utilisateur doit être supérieur à 0.");

            _repository.Delete(idUtilisateur);
        }

        /// <summary>
        /// Normalise le rôle pour garder uniquement les valeurs autorisées.
        /// </summary>
        private static string NormaliserRole(string? role)
        {
            string roleNettoye = (role ?? string.Empty).Trim().ToUpperInvariant();

            if (roleNettoye == "ADMIN")
                return "ADMIN";

            if (roleNettoye == "TECHNICIEN")
                return "TECHNICIEN";

            throw new ArgumentException("Le rôle doit être ADMIN ou TECHNICIEN.", nameof(role));
        }
    }
}
