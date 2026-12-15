using System.Text.Json;
using E_commerce.Models;

namespace E_commerce.Services
{
    public class PanierService : IPanierService
    {
        private const string CleSession = "Panier";
        private readonly IHttpContextAccessor _http;

        public PanierService(IHttpContextAccessor http)
        {
            _http = http;
        }

        private ISession Session => _http.HttpContext!.Session;

        public Panier Lire()
        {
            var json = Session.GetString(CleSession);
            return json == null
                ? new Panier()
                : JsonSerializer.Deserialize<Panier>(json) ?? new Panier();
        }

        public void Enregistrer(Panier panier)
        {
            Session.SetString(CleSession, JsonSerializer.Serialize(panier));
        }
    }
}