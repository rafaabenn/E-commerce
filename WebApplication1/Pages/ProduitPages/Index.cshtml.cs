using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using E_commerce.Models;

namespace E_commerce.Pages.ProduitPages;

public class IndexModel : PageModel
{
    private readonly E_commerceContext _context;

    public IndexModel(E_commerceContext context)
    {
        _context = context;
    }

    public IList<Produit> Produit { get; set; } = default!;
    // Texte tapé dans la barre de recherche
    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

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

        // Filtre sur le nom si quelque chose a été tapé
        if (!string.IsNullOrEmpty(SearchString))
        {
            produits = produits.Where(p => p.Nom.Contains(SearchString));
        }

        // Filtre sur la catégorie si une catégorie a été choisie
        if (!string.IsNullOrEmpty(ProduitCategorie))
        {
            produits = produits.Where(p => p.Categorie == ProduitCategorie);
        }

        Categories = new SelectList(await categoriesQuery.Distinct().ToListAsync());
        Produit = await produits.ToListAsync();
    }
}
