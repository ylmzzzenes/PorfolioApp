using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApp.Application.Abstractions.Abstract;
using PortfolioApp.Domain.Entities;

namespace PortfolioApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IPostRepository _postRepository;

        public AdminController(
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            IPostRepository postRepository)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _postRepository = postRepository;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.UserCount = await _userManager.Users.CountAsync();
            ViewBag.RoleCount = await _roleManager.Roles.CountAsync();
            ViewBag.PostCount = await _postRepository.Posts.CountAsync();
            return View();
        }
    }
}
