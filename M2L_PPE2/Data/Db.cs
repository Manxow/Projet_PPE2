using MySql.Data.MySqlClient;

namespace M2L_PPE2.Data
{
    /// <summary>
    /// Classe utilitaire pour créer une connexion MySQL.
    /// </summary>
    public static class Db
    {
        /// <summary>
        /// Crée une connexion MySQL prête à être ouverte.
        /// </summary>
        public static MySqlConnection CreateConnection()
        {
            return new MySqlConnection(DbConfig.ConnectionString);
        }

        /// <summary>
        /// Teste la connexion à la base MySQL.
        /// </summary>
        public static bool TestConnection()
        {
            using var cn = CreateConnection();
            cn.Open();
            return cn.State == System.Data.ConnectionState.Open;
        }
    }
}
