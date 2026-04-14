namespace M2L_PPE2.Models
{
    /// <summary>
    /// Fiche d'intégration d'un équipement (une seule fiche par équipement).
    /// Correspond à la table "integration" en base de données.
    /// Relation : une fiche est liée à un seul équipement (clé étrangère id_equipement).
    /// </summary>
    public class Integration
    {
        private int _idIntegration;
        private int _idEquipement;
        private bool _antivirusInstalle;
        private bool _agentInventaireInstalle;
        private bool _ipAutoActivee;
        private bool _sauvegardeActivee;
        private bool _misesAJourAuto;
        private string _commentaire = string.Empty;

        // Identifiant unique de la fiche d'intégration (clé primaire en base)
        public int IdIntegration
        {
            get { return _idIntegration; }
            set { _idIntegration = value; }
        }

        // Clé étrangère vers l'équipement concerné
        public int IdEquipement
        {
            get { return _idEquipement; }
            set { _idEquipement = value; }
        }

        // --- Les 5 étapes de la procédure d'intégration ---

        // Est-ce que l'antivirus a été installé ?
        public bool AntivirusInstalle
        {
            get { return _antivirusInstalle; }
            set { _antivirusInstalle = value; }
        }

        // Est-ce que l'agent d'inventaire a été installé ?
        public bool AgentInventaireInstalle
        {
            get { return _agentInventaireInstalle; }
            set { _agentInventaireInstalle = value; }
        }

        // Est-ce que l'IP automatique (DHCP) a été activée ?
        public bool IpAutoActivee
        {
            get { return _ipAutoActivee; }
            set { _ipAutoActivee = value; }
        }

        // Est-ce que la sauvegarde a été activée ?
        public bool SauvegardeActivee
        {
            get { return _sauvegardeActivee; }
            set { _sauvegardeActivee = value; }
        }

        // Est-ce que les mises à jour automatiques ont été activées ?
        public bool MisesAJourAuto
        {
            get { return _misesAJourAuto; }
            set { _misesAJourAuto = value; }
        }

        // Commentaire libre du technicien
        public string Commentaire
        {
            get { return _commentaire; }
            set { _commentaire = value; }
        }

        /// <summary>
        /// Règle métier : l'équipement est conforme si et seulement si
        /// les 5 étapes de la procédure d'intégration sont toutes validées.
        /// </summary>
        public bool Conforme
        {
            get
            {
                return AntivirusInstalle
                    && AgentInventaireInstalle
                    && IpAutoActivee
                    && SauvegardeActivee
                    && MisesAJourAuto;
            }
        }
    }
}
