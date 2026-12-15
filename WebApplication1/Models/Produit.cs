using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_commerce.Models   
{
    public class Produit
    {
        public int Id { get; set; }

        [Display(Name = "Nom du produit")]
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(30, ErrorMessage = "Le nom ne doit pas dépasser 30 caractères")]
        [RegularExpression(@"^[a-zA-Z0-9À-ÿ\s\-]+$", ErrorMessage = "Lettres, chiffres, espaces et tirets uniquement")]
        public string Nom { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [StringLength(500, ErrorMessage = "500 caractères maximum")]

        public string? Description { get; set; }

        [Display(Name = "Prix")]
        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Range(0.01, 100000, ErrorMessage = "Le prix doit être positif")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Prix { get; set; }

        [Display(Name = "Quantité en stock")]
        [Range(0, 10000, ErrorMessage = "Le stock doit être compris entre 0 et 10 000")]
        public int Stock { get; set; }

        [Display(Name = "Catégorie")]
        [Required(ErrorMessage = "La catégorie est obligatoire")]
        [StringLength(50, ErrorMessage = "50 caractères maximum")]
        [RegularExpression(@"^[A-Z].*$", ErrorMessage = "La catégorie doit commencer par une majuscule")]
        public string? Categorie { get; set; }

        [Display(Name = "Marque")]
        [StringLength(50, ErrorMessage = "50 caractères maximum")]
        public string? Marque { get; set; }

        [Display(Name = "Note")]
        [Range(0, 5, ErrorMessage = "La note doit être entre 0 et 5")]
        public int Note { get; set; }

        [Display(Name = "Image")]
        [StringLength(200)]
        public string? ImageUrl { get; set; }
    }
}