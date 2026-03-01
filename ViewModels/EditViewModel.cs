using System.ComponentModel.DataAnnotations;

namespace PortfolioApp.ViewModels
{
    public class EditViewModel
    {
        public string? Id { get; set; } 
        public string? FullName { get; set; } 

        [EmailAddress]
        public string? Email { get; set; } 
        
        [DataType(DataType.Password)]
        public string? Password { get; set; }
        
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Parola Eşleşmiyor.")]
        public string? ConfirmPassword { get; set; } 
        public IList<string>? SelectedRoles { get; set; }
        public string? ExistingProfilePicture { get; set; }

        public IFormFile? ProfilImage { get; set; }
    }
}
