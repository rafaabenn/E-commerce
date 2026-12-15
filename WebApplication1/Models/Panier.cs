namespace E_commerce.Models
{
    public class Panier
    {
        public List<LignePanier> Lignes { get; set; } = new();

        public int NombreArticles => Lignes.Sum(l => l.Quantite);
        public decimal Total => Lignes.Sum(l => l.SousTotal);

        // Renvoie un message d'erreur, ou null si tout va bien
        public string? Ajouter(Produit produit, int quantite = 1)
        {
            var ligne = Lignes.FirstOrDefault(l => l.ProduitId == produit.Id);
            int dejaDansPanier = ligne?.Quantite ?? 0;

            // Règle : on ne dépasse pas le stock
            if (dejaDansPanier + quantite > produit.Stock)
                return $"Stock insuffisant pour {produit.Nom} (disponible : {produit.Stock}).";

            // Règle : pas de doublon, on augmente la quantité
            if (ligne == null)
                Lignes.Add(new LignePanier
                {
                    ProduitId = produit.Id,
                    Nom = produit.Nom,
                    PrixUnitaire = produit.Prix,
                    Quantite = quantite,
                    ImageUrl = produit.ImageUrl
                });
            else
                ligne.Quantite += quantite;

            return null;
        }

        public string? ModifierQuantite(int produitId, int quantite, int stock)
        {
            var ligne = Lignes.FirstOrDefault(l => l.ProduitId == produitId);
            if (ligne == null) return "Produit absent du panier.";
            if (quantite < 1) { Lignes.Remove(ligne); return null; }   // 0 = retirer
            if (quantite > stock) return $"Stock insuffisant (disponible : {stock}).";
            ligne.Quantite = quantite;
            return null;
        }

        public void Retirer(int produitId) => Lignes.RemoveAll(l => l.ProduitId == produitId);

        public void Vider() => Lignes.Clear();
    }
}