using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApp.Application.Abstractions.Abstract;

namespace PortfolioApp.ViewComponents
{
    public class TagsMenu:ViewComponent
    {
        private readonly ITagRepository _tagRepository;

        public TagsMenu(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(await
                        _tagRepository
                        .Tags
                        .ToListAsync()
                );
        }
    }
}
