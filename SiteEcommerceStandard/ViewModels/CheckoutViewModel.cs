using System.ComponentModel.DataAnnotations;
using SiteEcommerceStandard.Models;

namespace SiteEcommerceStandard.ViewModels
{
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Le nom complet est obligatoire")]
        [StringLength(150)]
        [Display(Name = "Nom complet")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse de livraison est obligatoire")]
        [StringLength(250)]
        [Display(Name = "Adresse de livraison")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ville est obligatoire")]
        [StringLength(100)]
        [Display(Name = "Ville")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le code postal est obligatoire")]
        [StringLength(20)]
        [Display(Name = "Code postal")]
        public string PostalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le numéro de téléphone est obligatoire")]
        [StringLength(20)]
        [Display(Name = "Téléphone")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Pour l'affichage du récapitulatif de commande
        public List<CartItem> CartItems { get; set; } = new();
        public decimal TotalAmount { get; set; }
    }
}