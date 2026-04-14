using M2L_PPE2.Models;
using M2L_PPE2.Utils;
using MySql.Data.MySqlClient;

namespace M2L_PPE2.DataAccess
{
    /// <summary>
    /// Accès aux données pour la table integration (une fiche par équipement).
    /// </summary>
    public class IntegrationRepository
    {
        /// <summary>
        /// Retourne la fiche d'intégration d'un équipement (ou null si inexistante).
        /// </summary>
        public Integration? GetByEquipement(int idEquipement)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
SELECT id_integration, id_equipement, antivirus_installe, agent_inventaire_installe, ip_auto_activee, sauvegarde_activee, maj_auto_activees, commentaire
FROM integration
WHERE id_equipement = @id
LIMIT 1;";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@id", idEquipement);

                using MySqlDataReader rdr = cmd.ExecuteReader();
                if (!rdr.Read())
                    return null;

                Integration fiche = new Integration();
                fiche.IdIntegration = rdr.GetInt32("id_integration");
                fiche.IdEquipement = rdr.GetInt32("id_equipement");
                fiche.AntivirusInstalle = rdr.GetBoolean("antivirus_installe");
                fiche.AgentInventaireInstalle = rdr.GetBoolean("agent_inventaire_installe");
                fiche.IpAutoActivee = rdr.GetBoolean("ip_auto_activee");
                fiche.SauvegardeActivee = rdr.GetBoolean("sauvegarde_activee");
                fiche.MisesAJourAuto = rdr.GetBoolean("maj_auto_activees");
                fiche.Commentaire = rdr.IsDBNull(rdr.GetOrdinal("commentaire")) ? string.Empty : rdr.GetString("commentaire");

                return fiche;
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la lecture de la fiche d'intégration.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la lecture de la fiche d'intégration.", ex);
            }
        }

        /// <summary>
        /// Insère une nouvelle fiche d'intégration.
        /// </summary>
        public void Insert(Integration fiche)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
INSERT INTO integration
(id_equipement, antivirus_installe, agent_inventaire_installe, ip_auto_activee, sauvegarde_activee, maj_auto_activees, commentaire, conforme)
VALUES
(@idEquipement, @antivirus, @agent, @ip, @sauvegarde, @maj, @commentaire, @conforme);";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                AjouterParametresCommuns(fiche, cmd);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de l'ajout de la fiche d'intégration.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de l'ajout de la fiche d'intégration.", ex);
            }
        }

        /// <summary>
        /// Met à jour une fiche d'intégration existante.
        /// </summary>
        public void Update(Integration fiche)
        {
            try
            {
                using MySqlConnection cn = Db.CreateConnection();
                cn.Open();

                const string sql = @"
UPDATE integration
SET antivirus_installe = @antivirus,
    agent_inventaire_installe = @agent,
    ip_auto_activee = @ip,
    sauvegarde_activee = @sauvegarde,
    maj_auto_activees = @maj,
    commentaire = @commentaire,
    conforme = @conforme
WHERE id_integration = @idIntegration;";

                using MySqlCommand cmd = new MySqlCommand(sql, cn);
                AjouterParametresCommuns(fiche, cmd);
                cmd.Parameters.AddWithValue("@idIntegration", fiche.IdIntegration);
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                throw new ApplicationException("Erreur SQL lors de la modification de la fiche d'intégration.", ex);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erreur lors de la modification de la fiche d'intégration.", ex);
            }
        }

        /// <summary>
        /// Insère ou met à jour la fiche (1 seule par équipement).
        /// </summary>
        public void Upsert(Integration fiche)
        {
            Integration? ficheExistante = GetByEquipement(fiche.IdEquipement);
            if (ficheExistante == null)
            {
                Insert(fiche);
                return;
            }

            fiche.IdIntegration = ficheExistante.IdIntegration;
            Update(fiche);
        }

        /// <summary>
        /// Ajoute les paramètres SQL communs à l'insertion et à la mise à jour.
        /// </summary>
        private static void AjouterParametresCommuns(Integration fiche, MySqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@idEquipement", fiche.IdEquipement);
            cmd.Parameters.AddWithValue("@antivirus", fiche.AntivirusInstalle);
            cmd.Parameters.AddWithValue("@agent", fiche.AgentInventaireInstalle);
            cmd.Parameters.AddWithValue("@ip", fiche.IpAutoActivee);
            cmd.Parameters.AddWithValue("@sauvegarde", fiche.SauvegardeActivee);
            cmd.Parameters.AddWithValue("@maj", fiche.MisesAJourAuto);
            cmd.Parameters.AddWithValue("@commentaire", string.IsNullOrWhiteSpace(fiche.Commentaire) ? DBNull.Value : fiche.Commentaire);
            cmd.Parameters.AddWithValue("@conforme", fiche.Conforme);
        }
    }
}
