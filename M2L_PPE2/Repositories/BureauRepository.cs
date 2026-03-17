using M2L_PPE2.Data;
using M2L_PPE2.Models;
using MySql.Data.MySqlClient;

namespace M2L_PPE2.Repositories
{
    /// <summary>
    /// Accès aux données pour la table bureau (CRUD).
    /// Avec jointure vers ligue pour afficher le nom de la ligue.
    /// </summary>
    public class BureauRepository
    {
        public List<Bureau> GetAll()
        {
            try
            {
                var bureaux = new List<Bureau>();

                using var cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
SELECT b.id_bureau,
       b.nom_bureau,
       b.id_ligue,
       l.nom_ligue
FROM bureau b
INNER JOIN ligue l ON l.id_ligue = b.id_ligue
ORDER BY l.nom_ligue, b.nom_bureau;";

                using var cmd = new MySqlCommand(sql, cn);
                using var rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    bureaux.Add(new Bureau
                    {
                        IdBureau = rdr.GetInt32("id_bureau"),
                        NomBureau = rdr.GetString("nom_bureau"),
                        IdLigue = rdr.GetInt32("id_ligue"),
                        NomLigue = rdr.GetString("nom_ligue")
                    });
                }

                return bureaux;
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la lecture des bureaux.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la lecture des bureaux.", ex);
            }
        }

        public void Insert(string nomBureau, int idLigue)
        {
            try
            {
                using var cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"INSERT INTO bureau (nom_bureau, id_ligue) VALUES (@nom, @idLigue);";
                using var cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@nom", nomBureau);
                cmd.Parameters.AddWithValue("@idLigue", idLigue);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de l'ajout du bureau.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de l'ajout du bureau.", ex);
            }
        }

        public void Update(int idBureau, string nomBureau, int idLigue)
        {
            try
            {
                using var cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
UPDATE bureau
SET nom_bureau = @nom,
    id_ligue = @idLigue
WHERE id_bureau = @id;";

                using var cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id", idBureau);
                cmd.Parameters.AddWithValue("@nom", nomBureau);
                cmd.Parameters.AddWithValue("@idLigue", idLigue);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la modification du bureau.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la modification du bureau.", ex);
            }
        }

        public void Delete(int idBureau)
        {
            try
            {
                using var cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"DELETE FROM bureau WHERE id_bureau = @id;";
                using var cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id", idBureau);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la suppression du bureau.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la suppression du bureau.", ex);
            }
        }
    }
}
