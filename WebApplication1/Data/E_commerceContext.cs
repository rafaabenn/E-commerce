using Microsoft.EntityFrameworkCore;

public class E_commerceContext(DbContextOptions<E_commerceContext> options) : DbContext(options)
{
    public DbSet<E_commerce.Models.Produit> Produit { get; set; } = default!;
}
