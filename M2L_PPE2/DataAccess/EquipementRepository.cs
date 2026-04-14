using M2L_PPE2.Models;
using M2L_PPE2.Utils;
using MySql.Data.MySqlClient;

namespace M2L_PPE2.DataAccess
{
    /// <summary>
    /// Accès aux données pour la table equipement (CRUD simple, MySQL).
    /// </summary>
    public class EquipementRepository
    {
        /// <summary>
        /// Retourne tous les équipements sans filtre.
        /// </summary>
        public List<Equipement> GetAll()
        {
            return GetByFilters(null, null, null, null);
        }

        /// <summary>
        /// Retourne les équipements filtrés (ligue, bureau, type, statut).
        /// </summary>
        public List<Equipement> GetByFilters(string? nomLigue, int? idBureau, string? typeEquipement, string? statut)
        {
            try
            {
                List<Equipement> equipements = new List<Equipement>();

                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
SELECT e.id_equipement,
       e.type_equipement,
       e.numero_inventaire,
       e.marque,
       e.modele,
       e.numero_serie,
       e.numero_prise,
       e.nom_reseau,
       e.statut,
       e.id_bureau,
       b.code_bureau,
       b.nom_bureau,
       l.nom_ligue
FROM equipement e
INNER JOIN bureau b ON b.id_bureau = e.id_bureau
INNER JOIN ligue l ON l.id_ligue = b.id_ligue
WHERE (@nomLigue IS NULL OR l.nom_ligue = @nomLigue)
  AND (@idBureau IS NULL OR e.id_bureau = @idBureau)
  AND (@typeEquipement IS NULL OR e.type_equipement = @typeEquipement)
  AND (@statut IS NULL OR e.statut = @statut)
ORDER BY l.nom_ligue, b.code_bureau, e.numero_inventaire;";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@nomLigue", string.IsNullOrWhiteSpace(nomLigue) ? DBNull.Value : nomLigue);
                cmd.Parameters.AddWithValue("@idBureau", idBureau.HasValue && idBureau.Value > 0 ? idBureau.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@typeEquipement", string.IsNullOrWhiteSpace(typeEquipement) ? DBNull.Value : typeEquipement);
                cmd.Parameters.AddWithValue("@statut", string.IsNullOrWhiteSpace(statut) ? DBNull.Value : statut);

                using MySqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    string nomBureau;
                    if (rdr.IsDBNull(rdr.GetOrdinal("code_bureau")))
                        nomBureau = rdr.GetString("nom_bureau");
                    else
                        nomBureau = rdr.GetString("code_bureau");

                    Equipement equipement = new Equipement();
                    equipement.IdEquipement = rdr.GetInt32("id_equipement");
                    equipement.TypeEquipement = rdr.GetString("type_equipement");
                    equipement.NumeroInventaire = rdr.GetString("numero_inventaire");
                    equipement.Marque = rdr.GetString("marque");
                    equipement.Modele = rdr.GetString("modele");
                    equipement.NumeroSerie = rdr.IsDBNull(rdr.GetOrdinal("numero_serie")) ? string.Empty : rdr.GetString("numero_serie");
                    equipement.NumeroPrise = rdr.GetString("numero_prise");
                    equipement.NomReseau = rdr.GetString("nom_reseau");
                    equipement.Statut = rdr.GetString("statut");
                    equipement.IdBureau = rdr.GetInt32("id_bureau");
                    equipement.NomBureau = nomBureau;
                    equipement.NomLigue = rdr.GetString("nom_ligue");

                    equipements.Add(equipement);
                }

                return equipements;
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la lecture des équipements.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la lecture des équipements.", ex);
            }
        }

        /// <summary>
        /// Insère un nouvel équipement.
        /// </summary>
        public void Insert(Equipement equipement)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
INSERT INTO equipement
(type_equipement, numero_inventaire, marque, modele, numero_serie, numero_prise, nom_reseau, statut, id_bureau)
VALUES
(@type, @inv, @marque, @modele, @serie, @prise, @reseau, @statut, @idBureau);";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@type", equipement.TypeEquipement);
                cmd.Parameters.AddWithValue("@inv", equipement.NumeroInventaire);
                cmd.Parameters.AddWithValue("@marque", equipement.Marque);
                cmd.Parameters.AddWithValue("@modele", equipement.Modele);
                cmd.Parameters.AddWithValue("@serie", string.IsNullOrWhiteSpace(equipement.NumeroSerie) ? DBNull.Value : equipement.NumeroSerie);
                cmd.Parameters.AddWithValue("@prise", equipement.NumeroPrise);
                cmd.Parameters.AddWithValue("@reseau", equipement.NomReseau);
                cmd.Parameters.AddWithValue("@statut", equipement.Statut);
                cmd.Parameters.AddWithValue("@idBureau", equipement.IdBureau);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de l'ajout de l'équipement.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de l'ajout de l'équipement.", ex);
            }
        }

        /// <summary>
        /// Met à jour un équipement existant.
        /// </summary>
        public void Update(Equipement equipement)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
UPDATE equipement
SET type_equipement = @type,
    numero_inventaire = @inv,
    marque = @marque,
    modele = @modele,
    numero_serie = @serie,
    numero_prise = @prise,
    nom_reseau = @reseau,
    statut = @statut,
    id_bureau = @idBureau
WHERE id_equipement = @id;";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id", equipement.IdEquipement);
                cmd.Parameters.AddWithValue("@type", equipement.TypeEquipement);
                cmd.Parameters.AddWithValue("@inv", equipement.NumeroInventaire);
                cmd.Parameters.AddWithValue("@marque", equipement.Marque);
                cmd.Parameters.AddWithValue("@modele", equipement.Modele);
                cmd.Parameters.AddWithValue("@serie", string.IsNullOrWhiteSpace(equipement.NumeroSerie) ? DBNull.Value : equipement.NumeroSerie);
                cmd.Parameters.AddWithValue("@prise", equipement.NumeroPrise);
                cmd.Parameters.AddWithValue("@reseau", equipement.NomReseau);
                cmd.Parameters.AddWithValue("@statut", equipement.Statut);
                cmd.Parameters.AddWithValue("@idBureau", equipement.IdBureau);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la modification de l'équipement.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la modification de l'équipement.", ex);
            }
        }

        /// <summary>
        /// Supprime un équipement par son identifiant.
        /// </summary>
        public void Delete(int idEquipement)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = "DELETE FROM equipement WHERE id_equipement = @id;";
                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id", idEquipement);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la suppression de l'équipement.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la suppression de l'équipement.", ex);
            }
        }

        /// <summary>
        /// Met à jour uniquement le statut (utile après une fiche d'intégration).
        /// </summary>
        public void UpdateStatut(int idEquipement, string statut)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = "UPDATE equipement SET statut = @statut WHERE id_equipement = @id;";
                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id", idEquipement);
                cmd.Parameters.AddWithValue("@statut", statut);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la mise à jour du statut de l'équipement.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la mise à jour du statut de l'équipement.", ex);
            }
        }
    }
}
