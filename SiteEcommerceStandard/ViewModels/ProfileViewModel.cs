using System.ComponentModel.DataAnnotations;

namespace SiteEcommerceStandard.ViewModels
{
    public class ProfileViewModel
    {
        [Required]
        [Display(Name = "Prénom")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Nom")]
        public string LastName { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Indicatif")]
        public string CountryCode { get; set; } = "+216";

        [Display(Name = "Téléphone")]
        [RegularExpression(@"^\d{8,12}$", ErrorMessage = "Le numéro doit contenir entre 8 et 12 chiffres.")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Adresse")]
        public string? Address { get; set; }

        [Display(Name = "Ville")]
        public string? City { get; set; }
    }
}
