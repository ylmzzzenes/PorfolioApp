using PortfolioApp.Domain.Entities;

namespace PortfolioApp.ViewModels
{
    public class SearchResultViewModel
    {
        public string? Query { get; set; }

        public List<Post> Posts { get; set; } = new List<Post>();
        public List<AppUser> Users { get; set; } = new List<AppUser>();
    }
}