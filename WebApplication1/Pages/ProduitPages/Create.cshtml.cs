using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using E_commerce.Models;

namespace E_commerce.Pages.ProduitPages;

public class CreateModel : PageModel
{
    private readonly E_commerceContext _context;

    public CreateModel(E_commerceContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Produit Produit { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Produit.Add(Produit);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
