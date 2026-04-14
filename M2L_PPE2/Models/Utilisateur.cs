namespace M2L_PPE2.Models
{
    /// <summary>
    /// Représente un utilisateur de l'application (administrateur ou technicien).
    /// Correspond à la table "utilisateur" en base de données.
    /// Le rôle est stocké directement dans la table (pas de table d'association,
    /// car il n'y a que 2 rôles fixes et 1 seul rôle par utilisateur).
    /// </summary>
    public class Utilisateur
    {
        // Champs privés (style pédagogique BTS)
        private int _idUtilisateur;
        private string _loginUtilisateur = string.Empty;
        private string _motDePasseHash = string.Empty;
        private string _roleUtilisateur = "TECHNICIEN";
        private bool _actif = true;

        // Identifiant unique de l'utilisateur (clé primaire en base)
        public int IdUtilisateur
        {
            get { return _idUtilisateur; }
            set { _idUtilisateur = value; }
        }

        // Login de connexion (unique, sert à s'authentifier)
        public string LoginUtilisateur
        {
            get { return _loginUtilisateur; }
            set { _loginUtilisateur = value; }
        }

        // Mot de passe hashé en SHA-256 (on ne stocke jamais le mot de passe en clair)
        public string MotDePasseHash
        {
            get { return _motDePasseHash; }
            set { _motDePasseHash = value; }
        }

        // Rôle de l'utilisateur : "ADMIN" ou "TECHNICIEN"
        // ADMIN = accès complet, TECHNICIEN = accès limité
        public string RoleUtilisateur
        {
            get { return _roleUtilisateur; }
            set { _roleUtilisateur = value; }
        }

        // Indique si le compte est actif (un compte inactif ne peut pas se connecter)
        public bool Actif
        {
            get { return _actif; }
            set { _actif = value; }
        }
    }
}
