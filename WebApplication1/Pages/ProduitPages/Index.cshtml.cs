using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using E_commerce.Models;
using E_commerce.Services;

namespace E_commerce.Pages.ProduitPages;

public class IndexModel : PageModel
{
    private readonly E_commerceContext _context;
    private readonly IPanierService _panierService;

    public IndexModel(E_commerceContext context, IPanierService panierService)
    {
        _context = context;
        _panierService = panierService;
    }

    public IList<Produit> Produit { get; set; } = default!;
    // Texte tapé dans la barre de recherche
    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Tri { get; set; }

    // Liste des catégories pour la liste déroulante
    public SelectList? Categories { get; set; }

    // Catégorie choisie dans la liste déroulante
    [BindProperty(SupportsGet = true)]
    public string? ProduitCategorie { get; set; }

    public async Task OnGetAsync()
    {
        // Toutes les catégories, triées
        IQueryable<string?> categoriesQuery = from p in _context.Produit
                                              orderby p.Categorie
                                              select p.Categorie;

        // Point de départ : tous les produits (rien n'est encore lu en base)
        var produits = from p in _context.Produit
                       select p;

        // Filtre sur le nom OU la marque si quelque chose a été tapé
        if (!string.IsNullOrEmpty(SearchString))
        {
            produits = produits.Where(p => p.Nom.Contains(SearchString)
                                        || (p.Marque != null && p.Marque.Contains(SearchString)));
        }

        // Filtre sur la catégorie si une catégorie a été choisie
        if (!string.IsNullOrEmpty(ProduitCategorie))
        {
            produits = produits.Where(p => p.Categorie == ProduitCategorie);
        }

        Categories = new SelectList(await categoriesQuery.Distinct().ToListAsync());
        produits = Tri switch
        {
            "prix_asc" => produits.OrderBy(p => p.Prix),
            "prix_desc" => produits.OrderByDescending(p => p.Prix),
            _ => produits.OrderBy(p => p.Nom)
        };
        Produit = await produits.ToListAsync();
    }

    //le bouton l appelle avec asp-page-handler="AjouterAuPanier" et le produitId en parametre
    public async Task<IActionResult> OnPostAjouterAuPanierAsync(int id)
    {
        var produit = await _context.Produit.FindAsync(id);
        if (produit == null) return NotFound();

        var panier = _panierService.Lire();          // 1. lire le panier
        var erreur = panier.Ajouter(produit);        // 2. appliquer la règle

        if (erreur != null)
        {
            TempData["Erreur"] = erreur;
        }
        else
        {
            _panierService.Enregistrer(panier);      // 3. enregistrer
            TempData["Succes"] = $"{produit.Nom} a été ajouté au panier.";
        }

        return RedirectToPage();                     // 4. réafficher la page
    }


}
