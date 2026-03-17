namespace M2L_PPE2.Models
{
    /// <summary>
    /// Représente un utilisateur de l'application.
    /// (Version simple : CRUD utilisateurs + login/mdp)
    /// </summary>
    public class Utilisateur
    {
        public int IdUtilisateur { get; set; }

        public string LoginUtilisateur { get; set; } = string.Empty;

        /// <summary>
        /// Mot de passe hashé (ex: SHA-256 en hex) stocké en base.
        /// </summary>
        public string MotDePasseHash { get; set; } = string.Empty;

        public string RoleUtilisateur { get; set; } = "TECHNICIEN";

        public bool Actif { get; set; } = true;
    }
}
