namespace M2L_PPE2.Models
{
    /// <summary>
    /// Représente une ligue sportive hébergée par la M2L.
    /// Correspond à la table "ligue" en base de données.
    /// Une ligue peut occuper un ou plusieurs bureaux.
    /// </summary>
    public class Ligue
    {
        private int _idLigue;
        private string _codeLigue = string.Empty;
        private string _nomLigue = string.Empty;

        // Identifiant unique de la ligue (clé primaire en base)
        public int IdLigue
        {
            get { return _idLigue; }
            set { _idLigue = value; }
        }

        // Code court de la ligue (ex: "LIG-001")
        public string CodeLigue
        {
            get { return _codeLigue; }
            set { _codeLigue = value; }
        }

        // Nom complet de la ligue (ex: "Ligue de Football")
        public string NomLigue
        {
            get { return _nomLigue; }
            set { _nomLigue = value; }
        }
    }
}
