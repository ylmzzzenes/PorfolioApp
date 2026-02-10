using System.ComponentModel.DataAnnotations;
using System.Globalization;


namespace PortfolioApp.Data.Models
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [Display(Name="Ad-Soyad")]
        public string FullName { get; set; } = string.Empty;


        [Required]
        [EmailAddress]
        [Display(Name ="Eposta")]
        public string Email { get; set; } = string.Empty;


        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Parola")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),ErrorMessage ="Parola eşleşmiyor")]
        [Display(Name = "Parola Tekrar")]
        public string ConfirmPassword { get; set; } = string.Empty;

        


    }
}
