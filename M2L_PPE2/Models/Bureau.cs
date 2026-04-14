namespace M2L_PPE2.Models
{
    /// <summary>
    /// Représente un bureau occupé par une ligue dans les locaux de la M2L.
    /// Correspond à la table "bureau" en base de données.
    /// Relation : un bureau appartient à une seule ligue (clé étrangère id_ligue).
    /// </summary>
    public class Bureau
    {
        private int _idBureau;
        private string _nomBureau = string.Empty;
        private string _codeBureau = string.Empty;
        private string _batiment = string.Empty;
        private string _etage = string.Empty;
        private string _numeroSalle = string.Empty;
        private int _idLigue;
        private string _nomLigue = string.Empty;

        // Identifiant unique du bureau (clé primaire en base)
        public int IdBureau
        {
            get { return _idBureau; }
            set { _idBureau = value; }
        }

        // Nom du bureau (utilisé pour l'affichage)
        public string NomBureau
        {
            get { return _nomBureau; }
            set { _nomBureau = value; }
        }

        // Code court du bureau (ex: "BUR-001")
        public string CodeBureau
        {
            get { return _codeBureau; }
            set { _codeBureau = value; }
        }

        // Bâtiment où se trouve le bureau (ex: "A", "B")
        public string Batiment
        {
            get { return _batiment; }
            set { _batiment = value; }
        }

        // Étage du bureau (ex: "1", "RDC")
        public string Etage
        {
            get { return _etage; }
            set { _etage = value; }
        }

        // Numéro de salle (ex: "S01")
        public string NumeroSalle
        {
            get { return _numeroSalle; }
            set { _numeroSalle = value; }
        }

        // Clé étrangère vers la ligue propriétaire du bureau
        public int IdLigue
        {
            get { return _idLigue; }
            set { _idLigue = value; }
        }

        // Nom de la ligue (récupéré par jointure SQL, pour l'affichage dans le DataGridView)
        public string NomLigue
        {
            get { return _nomLigue; }
            set { _nomLigue = value; }
        }
    }
}
