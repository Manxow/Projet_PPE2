using MySql.Data.MySqlClient;

namespace M2L_PPE2.Utils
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
            using (MySqlConnection cn = CreateConnection())
            {
                cn.Open();
                return cn.State == System.Data.ConnectionState.Open;
            }
        }

        /// <summary>
        /// Étape 1 BTS : aligne le schéma MySQL réel avec le schéma attendu par le code.
        /// Cette méthode est idempotente (peut être relancée sans casser la base).
        /// </summary>
        public static void EnsureSchemaStep1()
        {
            using (MySqlConnection cn = CreateConnection())
            {
                cn.Open();

                using (MySqlTransaction tx = cn.BeginTransaction())
                {
                    // Equipement : colonnes métier attendues par le code
                    EnsureColumn(cn, tx, "equipement", "numero_inventaire", "VARCHAR(64) NOT NULL DEFAULT ''");
                    EnsureColumn(cn, tx, "equipement", "marque", "VARCHAR(100) NOT NULL DEFAULT ''");
                    EnsureColumn(cn, tx, "equipement", "modele", "VARCHAR(100) NOT NULL DEFAULT ''");
                    EnsureColumn(cn, tx, "equipement", "numero_serie", "VARCHAR(100) NULL");
                    EnsureColumn(cn, tx, "equipement", "numero_prise", "VARCHAR(50) NOT NULL DEFAULT ''");
                    EnsureColumn(cn, tx, "equipement", "nom_reseau", "VARCHAR(100) NOT NULL DEFAULT ''");
                    EnsureColumn(cn, tx, "equipement", "statut", "VARCHAR(20) NOT NULL DEFAULT 'EN_ATTENTE'");

                    // Si l'ancienne colonne libelle existe, on l'utilise pour préremplir numero_inventaire
                    if (ColumnExists(cn, tx, "equipement", "libelle"))
                    {
                        ExecuteNonQuery(cn, tx, @"
UPDATE equipement
SET numero_inventaire = libelle
WHERE (numero_inventaire IS NULL OR numero_inventaire = '')
  AND libelle IS NOT NULL
  AND libelle <> ''; ");
                    }

                    // Valeurs minimales pour éviter les champs vides sur les anciennes lignes
                    ExecuteNonQuery(cn, tx, @"
UPDATE equipement
SET numero_inventaire = CONCAT('INV-', LPAD(id_equipement, 4, '0'))
WHERE numero_inventaire IS NULL OR numero_inventaire = ''; ");

                    ExecuteNonQuery(cn, tx, @"
UPDATE equipement
SET marque = 'N/C'
WHERE marque IS NULL OR marque = ''; ");

                    ExecuteNonQuery(cn, tx, @"
UPDATE equipement
SET modele = 'N/C'
WHERE modele IS NULL OR modele = ''; ");

                    ExecuteNonQuery(cn, tx, @"
UPDATE equipement
SET numero_prise = CONCAT('P-', LPAD(id_equipement, 2, '0'))
WHERE numero_prise IS NULL OR numero_prise = ''; ");

                    ExecuteNonQuery(cn, tx, @"
UPDATE equipement
SET nom_reseau = CONCAT('EQ-', LPAD(id_equipement, 3, '0'))
WHERE nom_reseau IS NULL OR nom_reseau = ''; ");

                    ExecuteNonQuery(cn, tx, @"
UPDATE equipement
SET statut = 'EN_ATTENTE'
WHERE statut IS NULL OR statut = ''; ");

                    // Integration : harmonisation des colonnes
                    if (ColumnExists(cn, tx, "integration", "ip_automatique") && !ColumnExists(cn, tx, "integration", "ip_auto_activee"))
                    {
                        ExecuteNonQuery(cn, tx, @"
ALTER TABLE integration
CHANGE COLUMN ip_automatique ip_auto_activee TINYINT(1) NOT NULL DEFAULT 0;");
                    }
                    else
                    {
                        EnsureColumn(cn, tx, "integration", "ip_auto_activee", "TINYINT(1) NOT NULL DEFAULT 0");
                    }

                    EnsureColumn(cn, tx, "integration", "conforme", "TINYINT(1) NOT NULL DEFAULT 0");

                    // Recalcule le conforme pour les anciennes lignes
                    ExecuteNonQuery(cn, tx, @"
UPDATE integration
SET conforme = (
    antivirus_installe
    AND agent_inventaire_installe
    AND ip_auto_activee
    AND sauvegarde_activee
    AND maj_auto_activees
);");

                    tx.Commit();
                }
            }
        }

        /// <summary>
        /// Étape 2 BTS : ajoute les champs métier de la ligue et du bureau.
        /// Cette méthode est idempotente.
        /// </summary>
        public static void EnsureSchemaStep2()
        {
            using (MySqlConnection cn = CreateConnection())
            {
                cn.Open();

                using (MySqlTransaction tx = cn.BeginTransaction())
                {
                    // Ligue : code + nom
                    EnsureColumn(cn, tx, "ligue", "code_ligue", "VARCHAR(20) NOT NULL DEFAULT ''");

                    ExecuteNonQuery(cn, tx, @"
UPDATE ligue
SET code_ligue = CONCAT('LIG-', LPAD(id_ligue, 3, '0'))
WHERE code_ligue IS NULL OR code_ligue = ''; ");

                    // Bureau : code + bâtiment + étage + salle
                    EnsureColumn(cn, tx, "bureau", "code_bureau", "VARCHAR(20) NOT NULL DEFAULT ''");
                    EnsureColumn(cn, tx, "bureau", "batiment", "VARCHAR(50) NOT NULL DEFAULT ''");
                    EnsureColumn(cn, tx, "bureau", "etage", "VARCHAR(20) NOT NULL DEFAULT ''");
                    EnsureColumn(cn, tx, "bureau", "numero_salle", "VARCHAR(20) NOT NULL DEFAULT ''");

                    ExecuteNonQuery(cn, tx, @"
UPDATE bureau
SET code_bureau = nom_bureau
WHERE (code_bureau IS NULL OR code_bureau = '')
  AND nom_bureau IS NOT NULL
  AND nom_bureau <> ''; ");

                    ExecuteNonQuery(cn, tx, @"
UPDATE bureau
SET code_bureau = CONCAT('BUR-', LPAD(id_bureau, 3, '0'))
WHERE code_bureau IS NULL OR code_bureau = ''; ");

                    ExecuteNonQuery(cn, tx, @"
UPDATE bureau
SET batiment = 'A'
WHERE batiment IS NULL OR batiment = ''; ");

                    ExecuteNonQuery(cn, tx, @"
UPDATE bureau
SET etage = '1'
WHERE etage IS NULL OR etage = ''; ");

                    ExecuteNonQuery(cn, tx, @"
UPDATE bureau
SET numero_salle = CONCAT('S', LPAD(id_bureau, 2, '0'))
WHERE numero_salle IS NULL OR numero_salle = ''; ");

                    tx.Commit();
                }
            }
        }

        /// <summary>
        /// Ajoute une colonne à une table si elle n'existe pas encore.
        /// Cette méthode est utilisée pour aligner le schéma MySQL avec le code.
        /// </summary>
        private static void EnsureColumn(MySqlConnection cn, MySqlTransaction tx, string tableName, string columnName, string sqlType)
        {
            if (ColumnExists(cn, tx, tableName, columnName))
                return;

            using (MySqlCommand cmd = new MySqlCommand($"ALTER TABLE {tableName} ADD COLUMN {columnName} {sqlType};", cn, tx))
            {
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Vérifie si une colonne existe dans une table MySQL.
        /// Utilise la table INFORMATION_SCHEMA.COLUMNS (standard SQL).
        /// </summary>
        private static bool ColumnExists(MySqlConnection cn, MySqlTransaction tx, string tableName, string columnName)
        {
            const string sql = @"
SELECT COUNT(*)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
  AND TABLE_NAME = @tableName
  AND COLUMN_NAME = @columnName;";

            using (MySqlCommand cmd = new MySqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@tableName", tableName);
                cmd.Parameters.AddWithValue("@columnName", columnName);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        /// <summary>
        /// Exécute une requête SQL qui ne retourne pas de résultat (INSERT, UPDATE, ALTER...).
        /// Utilisée en interne pour les migrations de schéma.
        /// </summary>
        private static void ExecuteNonQuery(MySqlConnection cn, MySqlTransaction tx, string sql)
        {
            using (MySqlCommand cmd = new MySqlCommand(sql, cn, tx))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
