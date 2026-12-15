using E_commerce.Models;

namespace E_commerce.Services
{
    public interface IPanierService
    {
        Panier Lire();
        void Enregistrer(Panier panier);
    }
}