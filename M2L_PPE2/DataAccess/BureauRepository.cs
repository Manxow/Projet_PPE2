using M2L_PPE2.Models;
using M2L_PPE2.Utils;
using MySql.Data.MySqlClient;

namespace M2L_PPE2.DataAccess
{
    /// <summary>
    /// Accès aux données pour la table bureau (CRUD).
    /// Avec jointure vers ligue pour afficher le nom de la ligue.
    /// </summary>
    public class BureauRepository
    {
        /// <summary>
        /// Retourne tous les bureaux avec le nom de leur ligue.
        /// </summary>
        public List<Bureau> GetAll()
        {
            try
            {
                List<Bureau> bureaux = new List<Bureau>();

                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
SELECT b.id_bureau,
       b.nom_bureau,
       b.code_bureau,
       b.batiment,
       b.etage,
       b.numero_salle,
       b.id_ligue,
       l.nom_ligue
FROM bureau b
INNER JOIN ligue l ON l.id_ligue = b.id_ligue
ORDER BY l.nom_ligue, b.code_bureau, b.nom_bureau;";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                using MySqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    string codeBureau = rdr.IsDBNull(rdr.GetOrdinal("code_bureau")) ? string.Empty : rdr.GetString("code_bureau");
                    string nomBureau = rdr.IsDBNull(rdr.GetOrdinal("nom_bureau")) ? string.Empty : rdr.GetString("nom_bureau");

                    Bureau bureau = new Bureau();
                    bureau.IdBureau = rdr.GetInt32("id_bureau");
                    bureau.NomBureau = string.IsNullOrWhiteSpace(nomBureau) ? codeBureau : nomBureau;
                    bureau.CodeBureau = codeBureau;
                    bureau.Batiment = rdr.IsDBNull(rdr.GetOrdinal("batiment")) ? string.Empty : rdr.GetString("batiment");
                    bureau.Etage = rdr.IsDBNull(rdr.GetOrdinal("etage")) ? string.Empty : rdr.GetString("etage");
                    bureau.NumeroSalle = rdr.IsDBNull(rdr.GetOrdinal("numero_salle")) ? string.Empty : rdr.GetString("numero_salle");
                    bureau.IdLigue = rdr.GetInt32("id_ligue");
                    bureau.NomLigue = rdr.GetString("nom_ligue");

                    bureaux.Add(bureau);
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

        /// <summary>
        /// Insère un nouveau bureau.
        /// </summary>
        public void Insert(string codeBureau, string batiment, string etage, string numeroSalle, int idLigue)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"INSERT INTO bureau (nom_bureau, code_bureau, batiment, etage, numero_salle, id_ligue)
VALUES (@nom, @code, @batiment, @etage, @salle, @idLigue);";
                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@nom", codeBureau);
                cmd.Parameters.AddWithValue("@code", codeBureau);
                cmd.Parameters.AddWithValue("@batiment", batiment);
                cmd.Parameters.AddWithValue("@etage", etage);
                cmd.Parameters.AddWithValue("@salle", numeroSalle);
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

        /// <summary>
        /// Met à jour un bureau existant.
        /// </summary>
        public void Update(int idBureau, string codeBureau, string batiment, string etage, string numeroSalle, int idLigue)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
UPDATE bureau
SET nom_bureau = @nom,
    code_bureau = @code,
    batiment = @batiment,
    etage = @etage,
    numero_salle = @salle,
    id_ligue = @idLigue
WHERE id_bureau = @id;";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id", idBureau);
                cmd.Parameters.AddWithValue("@nom", codeBureau);
                cmd.Parameters.AddWithValue("@code", codeBureau);
                cmd.Parameters.AddWithValue("@batiment", batiment);
                cmd.Parameters.AddWithValue("@etage", etage);
                cmd.Parameters.AddWithValue("@salle", numeroSalle);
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

        /// <summary>
        /// Supprime un bureau par son identifiant.
        /// </summary>
        public void Delete(int idBureau)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"DELETE FROM bureau WHERE id_bureau = @id;";
                using MySqlCommand cmd = new MySqlCommand(sql, cn);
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
