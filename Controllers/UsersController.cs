using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApp.Data.Data.Abstract;
using PortfolioApp.Data.Models;
using PortfolioApp.ViewModels;

namespace PortfolioApp.Controllers
{
    
    public class UsersController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IUserRepository _userRepository;

        private readonly IWebHostEnvironment _env;

        public UsersController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IWebHostEnvironment env,IUserRepository userRepository)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _userRepository = userRepository;
            _env = env;
        }
        public IActionResult Index()
        {
            return View(_userManager.Users);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }
            var user = await _userManager.FindByIdAsync(id);

            
            if (user != null)
            {
                ViewBag.Roles = await _roleManager.Roles.Select(i => i.Name).ToListAsync();
                return View(new EditViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    SelectedRoles = await _userManager.GetRolesAsync(user),
                    ExistingProfilePicture = user.ProfilePicture
                });
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, EditViewModel model)
        {
            if(id != model.Id)
            {
                return RedirectToAction("Index");
            }
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(id);

                if (user != null)
                {
                    user.Email = model.Email;
                    user.FullName = model.FullName;

                    
                    if (model.ProfilImage != null && model.ProfilImage.Length > 0)
                    {
                        
                        if (!string.IsNullOrEmpty(user.ProfilePicture))
                        {
                            var oldPath = Path.Combine(_env.WebRootPath, "images", user.ProfilePicture);
                            if (System.IO.File.Exists(oldPath))
                                System.IO.File.Delete(oldPath);
                        }

                       
                        var newFileName = UploadedImage(model.ProfilImage); 
                        if (!string.IsNullOrEmpty(newFileName))
                            user.ProfilePicture = newFileName;
                    }

                    
                }


                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded && !string.IsNullOrEmpty(model.Password))
                {
                    await _userManager.RemovePasswordAsync(user);
                    await _userManager.AddPasswordAsync(user, model.Password);
                }

                if(result.Succeeded)
                {
                    await _userManager.RemoveFromRolesAsync(user, await _userManager.GetRolesAsync(user));
                    if(model.SelectedRoles != null)
                    {
                        await _userManager.AddToRolesAsync(user, model.SelectedRoles);
                    }
                    return RedirectToAction("Index");
                }

                foreach(IdentityError err in result.Errors)
                {
                    ModelState.AddModelError("", err.Description);
                }
            }
            return View(model);
        }

        [HttpPost]
        public async  Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if(user != null)
            {
                await _userManager.DeleteAsync(user);
            }

            return RedirectToAction("Index");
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

        private string UploadedImage(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";

            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using(var fileStream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(fileStream);

            }
            return uniqueFileName;
        }


    }
}
