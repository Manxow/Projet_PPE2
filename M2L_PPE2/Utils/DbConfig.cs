namespace M2L_PPE2.Utils
{
    /// <summary>
    /// Stocke la configuration de connexion à la base MySQL.
    /// On centralise ici pour éviter de dupliquer la chaîne partout.
    /// </summary>
    public static class DbConfig
    {
        // IMPORTANT : adapte les valeurs à ton environnement WAMP/phpMyAdmin.
        // - Server : souvent "localhost"
        // - Database : nom de ta base
        // - Uid/Pwd : identifiants MySQL
        public static string ConnectionString
        {
            get
            {
                return "Server=localhost;Database=m2l_integration;Uid=root;Pwd=;SslMode=None;";
            }
        }
    }
}
