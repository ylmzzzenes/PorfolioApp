using Microsoft.AspNetCore.Mvc;
using PortfolioApp.Application.Abstractions.Abstract;
using PortfolioApp.Domain.Entities;
using PortfolioApp.ViewModels;

namespace PortfolioApp.Controllers
{
    public class SearchController : Controller
    {
        private readonly ISearchRepository<AppUser> _userSearchService;
        private readonly ISearchRepository<Post> _postSearchService;

        public SearchController(
            ISearchRepository<AppUser> userSearchService,
            ISearchRepository<Post> postSearchService)
        {
            _userSearchService = userSearchService;
            _postSearchService = postSearchService;
        }

        public IActionResult Index(string q)
        {
            var model = new SearchResultViewModel();

            if (!string.IsNullOrWhiteSpace(q))
            {
                model.Query = q;
                model.Users = _userSearchService.Search(q);
                model.Posts = _postSearchService.Search(q);
            }

            return View(model);
        }
    }
}
