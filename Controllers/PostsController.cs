using Google.Apis.Admin.Directory.directory_v1.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PortfolioApp.Data.Data.Abstract;
using PortfolioApp.Data.Models;
using PortfolioApp.ViewModels;
using System.Collections.Immutable;
using System.Security.Claims;


namespace PortfolioApp.Controllers
{
    public class PostsController : Controller
    {
        private readonly IPostRepository _postRepository;
        private readonly ICommentRepository _commentRepository;
        private readonly ITagRepository _tagRepository;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<AppUser> _userManager;

        public PostsController(IPostRepository postRepository, ICommentRepository commentRepository, ITagRepository tagRepository,IWebHostEnvironment env,UserManager<AppUser> userManager)
        {
            _postRepository = postRepository;
            _commentRepository = commentRepository;
            _tagRepository = tagRepository;
            _env = env;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index(string tag)
        {
            var posts = _postRepository.Posts.Where(i => i.IsActive);

            if (!string.IsNullOrEmpty(tag))
            {
                posts = posts.Where(x => x.Tags.Any(t => t.Url == tag));
            }
            return View(
                new PostsViewModel 
                { Posts = await posts.ToListAsync()});
        }

        public async Task<IActionResult> Details(string url)
        {
            return View(await
                _postRepository
                .Posts
                .Include(x =>x.AppUser)
                .Include(x =>x.Tags)
                .Include(x => x.Comments)
                .ThenInclude(x => x.AppUser)
                .FirstOrDefaultAsync(p => p.Url == url)
                );
        }

        public async Task<JsonResult> AddComment(int postId, string text)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.FindFirstValue(ClaimTypes.Name);
            var user =  await _userManager.FindByIdAsync(userId);
            var avatar = user?.ProfilePicture;

            var entity = new Comment 
            {
                Text =text,
                PostId = postId,
                AppUserId = userId!,
                PublishedOn = DateTime.Now
            };

            _commentRepository.CreateComment(entity);

            return Json(new 
            {
                userName,
                text,
                avatar,
                entity.PublishedOn
            });
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PostCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var post = new Post
            {
                Title = model.Title,
                Description = model.Description,
                Content = model.Content,
                Url = model.Url,
                CoverImagePath = model.CoverImagePath,
                AppUserId = userId!,
                PublishedOn = DateTime.Now,
                IsActive = model.IsActive
            };

            
                var newFileName = await SaveImageAsync(model.ImageFile);
                post.CoverImagePath = newFileName;
            

            _postRepository.CreatePost(post);

            return RedirectToAction("Index");
        }

        [Authorize]
        public async Task<IActionResult> List()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var role = User.FindFirstValue(ClaimTypes.Role);

            var posts = _postRepository.Posts;

            if (string.IsNullOrEmpty(role))
            {
                posts = posts.Where(x => x.AppUserId == userId);
            }

            return View(await posts.ToListAsync());
        }

        public IActionResult Edit (int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var post =
                _postRepository
                .Posts
                .Include(x => x.Tags)
                .FirstOrDefault(x => x.PostId == id);

            if(post == null)
            {
                return NotFound();
            }

            ViewBag.Tags = _tagRepository.Tags.ToList();
            return View(new PostCreateViewModel
            {
                PostId = post.PostId,
                Title = post.Title,
                Description = post.Description,
                Url = post.Url,
                Content = post.Content,
                IsActive = post.IsActive,
                CoverImagePath = post.CoverImagePath,
                Tags = post.Tags

            });
        }

        [Authorize]
        [HttpPost]
        public IActionResult Edit(PostCreateViewModel model, int[] tagIds)
        {
            if (ModelState.IsValid)
            {
                var entityUpdate = new Post
                {
                    PostId = model.PostId,
                    Title = model.Title,
                    Description = model.Description,
                    Url = model.Url,
                    Content = model.Content,
                    CoverImagePath = model.CoverImagePath,
                    IsActive = model.IsActive
                };

                if (User.FindFirstValue(ClaimTypes.Role) == "Admin")
                {
                    entityUpdate.IsActive = model.IsActive;
                }

                _postRepository.EditPost(entityUpdate, tagIds);
                return RedirectToAction("List");
            }
            ViewBag.Tags = _tagRepository.Tags.ToList();
            return View(model);
        }

        public IActionResult CreateTag()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateTag(TagViewModel model)
        {
            if (ModelState.IsValid)
            {
                var tag = new Tag 
                {
                    Text = model.Text,
                    Url = model.Url,
                    Color = model.Color
                };
                
                
                _tagRepository.CreateTag(tag);
                return RedirectToAction("Index");
            }

            return View(model);

        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(uploadsFolder);

            var ext = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{ext}";
            var path = Path.Combine(uploadsFolder, fileName);

            await using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }
    }
}
