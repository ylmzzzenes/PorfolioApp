using System.ComponentModel.DataAnnotations;

namespace PortfolioApp.ViewModels
{
    public class LoginViewModel
    {
        public string Email { get; set; } = string.Empty;
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; } = true;
    }
}
