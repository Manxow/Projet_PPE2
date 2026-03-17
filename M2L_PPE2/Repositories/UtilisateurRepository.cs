using System.Security.Cryptography;
using System.Text;
using M2L_PPE2.Data;
using M2L_PPE2.Models;
using MySql.Data.MySqlClient;

namespace M2L_PPE2.Repositories
{
    /// <summary>
    /// Accès aux données pour la table utilisateur (CRUD).
    /// </summary>
    public class UtilisateurRepository
    {
        public List<Utilisateur> GetAll()
        {
            try
            {
                var utilisateurs = new List<Utilisateur>();

                using var cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
SELECT id_utilisateur, login_utilisateur, mot_de_passe_hash, role_utilisateur, actif
FROM utilisateur
ORDER BY login_utilisateur;";

                using var cmd = new MySqlCommand(sql, cn);
                using var rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    utilisateurs.Add(new Utilisateur
                    {
                        IdUtilisateur = rdr.GetInt32("id_utilisateur"),
                        LoginUtilisateur = rdr.GetString("login_utilisateur"),
                        MotDePasseHash = rdr.GetString("mot_de_passe_hash"),
                        RoleUtilisateur = rdr.GetString("role_utilisateur"),
                        Actif = rdr.GetBoolean("actif")
                    });
                }

                return utilisateurs;
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la lecture des utilisateurs.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la lecture des utilisateurs.", ex);
            }
        }

        public void Insert(string login, string motDePasseClair, string role, bool actif)
        {
            try
            {
                using var cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
INSERT INTO utilisateur (login_utilisateur, mot_de_passe_hash, role_utilisateur, actif)
VALUES (@login, @hash, @role, @actif);";

                using var cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@hash", HashPassword(motDePasseClair));
                cmd.Parameters.AddWithValue("@role", role);
                cmd.Parameters.AddWithValue("@actif", actif);

                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de l'ajout de l'utilisateur.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de l'ajout de l'utilisateur.", ex);
            }
        }

        public void Update(int idUtilisateur, string login, string? motDePasseClair, string role, bool actif)
        {
            try
            {
                using var cn = Db.CreateConnection();
                cn.Open();

                // Si l'utilisateur ne saisit pas de nouveau mot de passe, on ne le modifie pas.
                if (string.IsNullOrWhiteSpace(motDePasseClair))
                {
                    const string sqlSansMdp = @"
UPDATE utilisateur
SET login_utilisateur = @login,
    role_utilisateur = @role,
    actif = @actif
WHERE id_utilisateur = @id;";

                    using var cmd = new MySqlCommand(sqlSansMdp, cn);
                    cmd.Parameters.AddWithValue("@id", idUtilisateur);
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.Parameters.AddWithValue("@actif", actif);
                    cmd.ExecuteNonQuery();
                    return;
                }

                const string sql = @"
UPDATE utilisateur
SET login_utilisateur = @login,
    mot_de_passe_hash = @hash,
    role_utilisateur = @role,
    actif = @actif
WHERE id_utilisateur = @id;";

                using var cmd2 = new MySqlCommand(sql, cn);
                cmd2.Parameters.AddWithValue("@id", idUtilisateur);
                cmd2.Parameters.AddWithValue("@login", login);
                cmd2.Parameters.AddWithValue("@hash", HashPassword(motDePasseClair));
                cmd2.Parameters.AddWithValue("@role", role);
                cmd2.Parameters.AddWithValue("@actif", actif);

                cmd2.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la modification de l'utilisateur.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la modification de l'utilisateur.", ex);
            }
        }

        public void Delete(int idUtilisateur)
        {
            try
            {
                using var cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"DELETE FROM utilisateur WHERE id_utilisateur = @id;";
                using var cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id", idUtilisateur);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la suppression de l'utilisateur.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la suppression de l'utilisateur.", ex);
            }
        }

        /// <summary>
        /// Hash simple (SHA-256) pédagogique.
        /// Pour BTS : suffisant pour montrer la notion de hash + stockage sécurisé.
        /// </summary>
        public static string HashPassword(string motDePasseClair)
        {
            var bytes = Encoding.UTF8.GetBytes(motDePasseClair);
            var hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash); // hex en majuscules
        }
    }
}
