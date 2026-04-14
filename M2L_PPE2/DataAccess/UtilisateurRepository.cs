using System.Security.Cryptography;
using System.Text;
using M2L_PPE2.Models;
using M2L_PPE2.Utils;
using MySql.Data.MySqlClient;

namespace M2L_PPE2.DataAccess
{
    /// <summary>
    /// Accès aux données pour la table utilisateur (CRUD).
    /// </summary>
    public class UtilisateurRepository
    {
        /// <summary>
        /// Récupère tous les utilisateurs depuis la base.
        /// </summary>
        public List<Utilisateur> GetAll()
        {
            try
            {
                List<Utilisateur> utilisateurs = new List<Utilisateur>();

                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
SELECT id_utilisateur, login_utilisateur, mot_de_passe_hash, role_utilisateur, actif
FROM utilisateur
ORDER BY login_utilisateur;";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                using MySqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    Utilisateur utilisateur = new Utilisateur();
                    utilisateur.IdUtilisateur = rdr.GetInt32("id_utilisateur");
                    utilisateur.LoginUtilisateur = rdr.GetString("login_utilisateur");
                    utilisateur.MotDePasseHash = rdr.GetString("mot_de_passe_hash");
                    utilisateur.RoleUtilisateur = rdr.GetString("role_utilisateur");
                    utilisateur.Actif = rdr.GetBoolean("actif");

                    utilisateurs.Add(utilisateur);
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

        /// <summary>
        /// Ajoute un nouvel utilisateur en base.
        /// </summary>
        public void Insert(string login, string motDePasseClair, string role, bool actif)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
INSERT INTO utilisateur (login_utilisateur, mot_de_passe_hash, role_utilisateur, actif)
VALUES (@login, @hash, @role, @actif);";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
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

        /// <summary>
        /// Modifie un utilisateur existant.
        /// </summary>
        public void Update(int idUtilisateur, string login, string? motDePasseClair, string role, bool actif)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                if (string.IsNullOrWhiteSpace(motDePasseClair))
                {
                    const string sqlSansMdp = @"
UPDATE utilisateur
SET login_utilisateur = @login,
    role_utilisateur = @role,
    actif = @actif
WHERE id_utilisateur = @id;";

                    using MySqlCommand cmd = new MySqlCommand(sqlSansMdp, cn);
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

                using MySqlCommand cmd2 = new MySqlCommand(sql, cn);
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

        /// <summary>
        /// Supprime un utilisateur.
        /// </summary>
        public void Delete(int idUtilisateur)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"DELETE FROM utilisateur WHERE id_utilisateur = @id;";
                using MySqlCommand cmd = new MySqlCommand(sql, cn);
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
        /// Vérifie le login / mot de passe et renvoie l'utilisateur actif correspondant.
        /// Retourne null si le couple n'est pas valide ou si le compte est inactif.
        /// </summary>
        public Utilisateur? Authenticate(string login, string motDePasseClair)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
SELECT id_utilisateur, login_utilisateur, mot_de_passe_hash, role_utilisateur, actif
FROM utilisateur
WHERE login_utilisateur = @login AND actif = 1
LIMIT 1;";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@login", login);

                using MySqlDataReader rdr = cmd.ExecuteReader();
                if (!rdr.Read())
                    return null;

                string hashEnBase = rdr.GetString("mot_de_passe_hash");
                string hashSaisi = HashPassword(motDePasseClair);

                if (!hashEnBase.Equals(hashSaisi, StringComparison.OrdinalIgnoreCase))
                    return null;

                Utilisateur utilisateur = new Utilisateur();
                utilisateur.IdUtilisateur = rdr.GetInt32("id_utilisateur");
                utilisateur.LoginUtilisateur = rdr.GetString("login_utilisateur");
                utilisateur.MotDePasseHash = hashEnBase;
                utilisateur.RoleUtilisateur = rdr.GetString("role_utilisateur");
                utilisateur.Actif = rdr.GetBoolean("actif");

                return utilisateur;
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de l'authentification.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de l'authentification.", ex);
            }
        }

        /// <summary>
        /// Hash simple (SHA-256) pédagogique.
        /// Pour BTS : suffisant pour montrer la notion de hash + stockage sécurisé.
        /// </summary>
        public static string HashPassword(string motDePasseClair)
        {
            byte[] bytesMotDePasse = Encoding.UTF8.GetBytes(motDePasseClair);
            byte[] hash = SHA256.HashData(bytesMotDePasse);
            return Convert.ToHexString(hash);
        }
    }
}
