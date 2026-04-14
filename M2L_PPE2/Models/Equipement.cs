namespace M2L_PPE2.Models
{
    /// <summary>
    /// Représente un équipement informatique (poste ou imprimante) installé dans un bureau.
    /// Correspond à la table "equipement" en base de données.
    /// Relation : un équipement appartient à un seul bureau (clé étrangère id_bureau).
    /// </summary>
    public class Equipement
    {
        private int _idEquipement;
        private string _typeEquipement = string.Empty;
        private string _numeroInventaire = string.Empty;
        private string _marque = string.Empty;
        private string _modele = string.Empty;
        private string _numeroSerie = string.Empty;
        private string _numeroPrise = string.Empty;
        private string _nomReseau = string.Empty;
        private string _statut = string.Empty;
        private int _idBureau;
        private string _nomBureau = string.Empty;
        private string _nomLigue = string.Empty;

        // Identifiant unique de l'équipement (clé primaire en base)
        public int IdEquipement
        {
            get { return _idEquipement; }
            set { _idEquipement = value; }
        }

        // Type d'équipement : "POSTE" ou "IMPRIMANTE"
        public string TypeEquipement
        {
            get { return _typeEquipement; }
            set { _typeEquipement = value; }
        }

        // Numéro d'inventaire unique de l'équipement (ex: "INV-0012")
        public string NumeroInventaire
        {
            get { return _numeroInventaire; }
            set { _numeroInventaire = value; }
        }

        // Marque de l'équipement (ex: "HP", "Dell")
        public string Marque
        {
            get { return _marque; }
            set { _marque = value; }
        }

        // Modèle de l'équipement (ex: "ProBook 450")
        public string Modele
        {
            get { return _modele; }
            set { _modele = value; }
        }

        // Numéro de série (optionnel, peut être vide)
        public string NumeroSerie
        {
            get { return _numeroSerie; }
            set { _numeroSerie = value; }
        }

        // Numéro de prise réseau utilisée (ex: "P-01")
        public string NumeroPrise
        {
            get { return _numeroPrise; }
            set { _numeroPrise = value; }
        }

        // Nom réseau de l'équipement (ex: "EQ-001")
        public string NomReseau
        {
            get { return _nomReseau; }
            set { _nomReseau = value; }
        }

        // Statut de l'équipement : EN_ATTENTE / INTEGRE / NON_CONFORME / HORS_SERVICE
        public string Statut
        {
            get { return _statut; }
            set { _statut = value; }
        }

        // Clé étrangère vers le bureau où se trouve l'équipement
        public int IdBureau
        {
            get { return _idBureau; }
            set { _idBureau = value; }
        }

        // Nom du bureau (récupéré par jointure SQL, pour l'affichage)
        public string NomBureau
        {
            get { return _nomBureau; }
            set { _nomBureau = value; }
        }

        // Nom de la ligue du bureau (récupéré par jointure SQL, pour l'affichage)
        public string NomLigue
        {
            get { return _nomLigue; }
            set { _nomLigue = value; }
        }
    }
}
