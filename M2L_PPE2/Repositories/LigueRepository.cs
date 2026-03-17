using M2L_PPE2.Data;
using M2L_PPE2.Models;
using MySql.Data.MySqlClient;

namespace M2L_PPE2.Repositories
{
    /// <summary>
    /// Accès aux données pour la table ligue (CRUD simple).
    /// </summary>
    public class LigueRepository
    {
        public List<Ligue> GetAll()
        {
            var ligues = new List<Ligue>();

            using var cn = Db.CreateConnection();
            cn.Open();

            const string sql = @"
SELECT id_ligue, nom_ligue
FROM ligue
ORDER BY nom_ligue;";

            using var cmd = new MySqlCommand(sql, cn);
            using var rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                ligues.Add(new Ligue
                {
                    IdLigue = rdr.GetInt32("id_ligue"),
                    NomLigue = rdr.GetString("nom_ligue")
                });
            }

            return ligues;
        }

        public void Insert(string nomLigue)
        {
            using var cn = Db.CreateConnection();
            cn.Open();

            const string sql = @"INSERT INTO ligue (nom_ligue) VALUES (@nom);";
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@nom", nomLigue);
            cmd.ExecuteNonQuery();
        }

        public void Update(int idLigue, string nomLigue)
        {
            using var cn = Db.CreateConnection();
            cn.Open();

            const string sql = @"UPDATE ligue SET nom_ligue = @nom WHERE id_ligue = @id;";
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", idLigue);
            cmd.Parameters.AddWithValue("@nom", nomLigue);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int idLigue)
        {
            using var cn = Db.CreateConnection();
            cn.Open();

            const string sql = @"DELETE FROM ligue WHERE id_ligue = @id;";
            using var cmd = new MySqlCommand(sql, cn);
            cmd.Parameters.AddWithValue("@id", idLigue);
            cmd.ExecuteNonQuery();
        }
    }
}
