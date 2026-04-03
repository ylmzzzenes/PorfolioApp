using PortfolioApp.Domain.Entities;

namespace PortfolioApp.ViewModels
{
    public class TagViewModel
    {
        public string? Text { get; set; }
        public string? Url { get; set; }
        public TagColors? Color { get; set; }
    }
}
