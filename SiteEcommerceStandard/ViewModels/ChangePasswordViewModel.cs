using System.ComponentModel.DataAnnotations;

namespace SiteEcommerceStandard.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Mot de passe actuel obligatoire")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe actuel")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nouveau mot de passe obligatoire")]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Minimum 6 caractères")]
        [Display(Name = "Nouveau mot de passe")]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Les mots de passe ne correspondent pas")]
        [Display(Name = "Confirmer le nouveau mot de passe")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}