using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using E_commerce.Models;

namespace E_commerce.Pages.ProduitPages;

public class DetailsModel : PageModel
{
    private readonly E_commerceContext _context;
    public DetailsModel(E_commerceContext context)
    {
        _context = context;
    }

    public Produit Produit { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var produit = await _context.Produit.FirstOrDefaultAsync(m => m.Id == id);
        if (produit is null)
        {
            return NotFound();
        }
        else
        {
            Produit = produit;
        }

        return Page();
    }
}
