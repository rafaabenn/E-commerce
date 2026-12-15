namespace E_commerce.Models
{
    public class LignePanier
    {
        public int ProduitId { get; set; }
        public string Nom { get; set; } = string.Empty;
        public decimal PrixUnitaire { get; set; }
        public int Quantite { get; set; }
        public string? ImageUrl { get; set; }

        // Calculé : n'est pas stocké
        public decimal SousTotal => PrixUnitaire * Quantite;
    }
}