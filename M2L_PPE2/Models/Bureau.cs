namespace M2L_PPE2.Models
{
    /// <summary>
    /// Représente un bureau.
    /// Un bureau appartient à une ligue.
    /// </summary>
    public class Bureau
    {
        public int IdBureau { get; set; }

        public string NomBureau { get; set; } = string.Empty;

        public int IdLigue { get; set; }

        // Propriété pratique pour l'affichage dans le DataGridView (jointure).
        public string NomLigue { get; set; } = string.Empty;
    }
}
