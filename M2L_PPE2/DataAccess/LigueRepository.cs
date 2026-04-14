using M2L_PPE2.Models;
using M2L_PPE2.Utils;
using MySql.Data.MySqlClient;

namespace M2L_PPE2.DataAccess
{
    /// <summary>
    /// Accès aux données pour la table ligue (CRUD simple).
    /// </summary>
    public class LigueRepository
    {
        /// <summary>
        /// Retourne toutes les ligues triées par nom.
        /// </summary>
        public List<Ligue> GetAll()
        {
            List<Ligue> ligues = new List<Ligue>();

            using MySqlConnection cn = Db.CreateConnection();
            cn.Open();

            const string sql = @"
SELECT id_ligue, code_ligue, nom_ligue
FROM ligue
ORDER BY nom_ligue;";

            using MySqlCommand cmd = new MySqlCommand(sql, cn);
            using MySqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                Ligue ligue = new Ligue();
                ligue.IdLigue = rdr.GetInt32("id_ligue");
                ligue.CodeLigue = rdr.IsDBNull(rdr.GetOrdinal("code_ligue")) ? string.Empty : rdr.GetString("code_ligue");
                ligue.NomLigue = rdr.GetString("nom_ligue");

                ligues.Add(ligue);
            }

            return ligues;
        }

        /// <summary>
        /// Insère une nouvelle ligue.
        /// </summary>
        public void Insert(string codeLigue, string nomLigue)
        {
            using MySqlConnection cn = Db.CreateConnection();
            cn.Open();

            const string sql = @"INSERT INTO ligue (code_ligue, nom_ligue) VALUES (@code, @nom);";
            using MySqlCommand cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@code", codeLigue);
            cmd.Parameters.AddWithValue("@nom", nomLigue);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Met à jour une ligue existante.
        /// </summary>
        public void Update(int idLigue, string codeLigue, string nomLigue)
        {
            using MySqlConnection cn = Db.CreateConnection();
            cn.Open();

            const string sql = @"UPDATE ligue SET code_ligue = @code, nom_ligue = @nom WHERE id_ligue = @id;";
            using MySqlCommand cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", idLigue);
            cmd.Parameters.AddWithValue("@code", codeLigue);
            cmd.Parameters.AddWithValue("@nom", nomLigue);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Supprime une ligue par son identifiant.
        /// </summary>
        public void Delete(int idLigue)
        {
            using MySqlConnection cn = Db.CreateConnection();
            cn.Open();

            const string sql = @"DELETE FROM ligue WHERE id_ligue = @id;";
            using MySqlCommand cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", idLigue);
            cmd.ExecuteNonQuery();
        }
    }
}
