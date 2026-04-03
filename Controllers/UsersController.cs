using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApp.Application.Abstractions.Abstract;
using PortfolioApp.Domain.Entities;
using PortfolioApp.ViewModels;
using System.Security.Claims;

namespace PortfolioApp.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly IUserManagementService _userManagementService;
        private readonly IUserRepository _userRepository;

        public UsersController(IUserManagementService userManagementService, IUserRepository userRepository)
        {
            _userManagementService = userManagementService;
            _userRepository = userRepository;
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            return View(_userManagementService.Users);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return RedirectToAction("Index");
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");
            var canManage = await _userManagementService.CanManageUserAsync(id, currentUserId, isAdmin);
            if (!canManage)
            {
                return Forbid();
            }

            var user = await _userManagementService.FindByIdAsync(id);
            if (user == null)
            {
                return RedirectToAction("Index");
            }

            var model = new EditViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                SelectedRoles = await _userManagementService.GetUserRolesAsync(user),
                ExistingProfilePicture = user.ProfilePicture
            };

            ViewBag.Roles = isAdmin ? await _userManagementService.GetRolesAsync() : new List<string>();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, EditViewModel model)
        {
            if (id != model.Id)
            {
                return Forbid();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");
            var canManage = await _userManagementService.CanManageUserAsync(id, currentUserId, isAdmin);
            if (!canManage)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                if (!isAdmin)
                {
                    model.SelectedRoles = null;
                }

                var user = new AppUser
                {
                    Id = model.Id!,
                    FullName = model.FullName,
                    Email = model.Email
                };

                var result = await _userManagementService.UpdateAsync(
                    user,
                    model.Password,
                    model.SelectedRoles,
                    isAdmin,
                    model.ProfilImage);
                if (result.Succeeded)
                {
                    if (isAdmin)
                    {
                        return RedirectToAction("Index");
                    }

                    return RedirectToAction("Profile", new { username = User.Identity?.Name });
                }

                foreach (var err in result.Errors)
                {
                    ModelState.AddModelError("", err.Description);
                }
            }

            ViewBag.Roles = isAdmin ? await _userManagementService.GetRolesAsync() : new List<string>();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async  Task<IActionResult> Delete(string id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");
            var canManage = await _userManagementService.CanManageUserAsync(id, currentUserId, isAdmin);
            if (!canManage)
            {
                return Forbid();
            }

            await _userManagementService.DeleteAsync(id);
            if (isAdmin)
            {
                return RedirectToAction("Index");
            }

            return RedirectToAction("Logout", "Account");
        }

        public IActionResult Profile(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return NotFound();
            }

            var user = _userRepository
                        .Users
                        .Include(x => x.Posts)
                        .Include(x =>x.Comments)
                        .ThenInclude(x => x.Post)
                        .FirstOrDefault(u => u.UserName == username);

            if(user == null)
            {
                return NotFound();
            }

            return View(user);
        }

    }
}
