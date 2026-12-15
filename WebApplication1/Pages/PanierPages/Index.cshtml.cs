using E_commerce.Models;
using E_commerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace E_commerce.Pages.PanierPages
{
    public class IndexModel : PageModel
    {
        private readonly IPanierService _panierService;
        private readonly E_commerceContext _context;

        public IndexModel(IPanierService panierService, E_commerceContext context)
        {
            _panierService = panierService;
            _context = context;
        }

        public Panier Panier { get; set; } = new();

        // Afficher le panier
        public void OnGet()
        {
            Panier = _panierService.Lire();
        }

        // Changer la quantité d'une ligne
        public async Task<IActionResult> OnPostModifierAsync(int produitId, int quantite)
        {
            var panier = _panierService.Lire();
            var produit = await _context.Produit.FindAsync(produitId);

            if (produit == null)
            {
                panier.Retirer(produitId);   // le produit n'existe plus en base
            }
            else
            {
                var erreur = panier.ModifierQuantite(produitId, quantite, produit.Stock);
                if (erreur != null)
                {
                    TempData["Erreur"] = erreur;
                    return RedirectToPage();
                }
            }

            _panierService.Enregistrer(panier);
            return RedirectToPage();
        }

        // Retirer une ligne
        public IActionResult OnPostRetirer(int produitId)
        {
            var panier = _panierService.Lire();
            panier.Retirer(produitId);
            _panierService.Enregistrer(panier);
            return RedirectToPage();
        }

        // Vider le panier
        public IActionResult OnPostVider()
        {
            var panier = _panierService.Lire();
            panier.Vider();
            _panierService.Enregistrer(panier);
            return RedirectToPage();
        }
    }
}