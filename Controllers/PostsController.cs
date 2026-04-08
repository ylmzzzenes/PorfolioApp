using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioApp.Application.Abstractions.Abstract;
using PortfolioApp.Domain.Entities;
using PortfolioApp.ViewModels;
using System.Security.Claims;

namespace PortfolioApp.Controllers
{
    public class PostsController : Controller
    {
        private readonly IPostRepository _postRepository;
        private readonly ICommentRepository _commentRepository;
        private readonly ITagRepository _tagRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPostManagementService _postManagementService;

        public PostsController(
            IPostRepository postRepository,
            ICommentRepository commentRepository,
            ITagRepository tagRepository,
            IUserRepository userRepository,
            IPostManagementService postManagementService)
        {
            _postRepository = postRepository;
            _commentRepository = commentRepository;
            _tagRepository = tagRepository;
            _userRepository = userRepository;
            _postManagementService = postManagementService;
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
            var post = await _postRepository
                .Posts
                .Include(x => x.AppUser)
                .Include(x => x.Tags)
                .Include(x => x.Images)
                .Include(x => x.Comments)
                .ThenInclude(x => x.AppUser)
                .FirstOrDefaultAsync(p => p.Url == url);

            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int postId, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return BadRequest();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var userName = User.FindFirstValue(ClaimTypes.Name);
            var user = await _userRepository.Users.FirstOrDefaultAsync(x => x.Id == userId);
            var avatar = user?.ProfilePicture;

            var entity = new Comment
            {
                Text = text.Trim(),
                PostId = postId,
                AppUserId = userId,
                PublishedOn = DateTime.Now
            };

            _commentRepository.CreateComment(entity);

            return Json(new
            {
                userName,
                text = entity.Text,
                avatar,
                entity.PublishedOn
            });
        }

        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostCreateViewModel model)
        {
            var selectedFiles = model.ImageFiles?.Where(f => f.Length > 0).ToList() ?? new List<IFormFile>();
            if (selectedFiles.Count > 1 && !model.CoverIndex.HasValue)
            {
                ModelState.AddModelError(nameof(model.CoverIndex), "Birden fazla görsel yüklediğinizde kapak görselini seçmelisiniz.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Forbid();
            }

            var post = new Post
            {
                Title = model.Title,
                Description = model.Description,
                Content = model.Content,
                Url = model.Url,
                AppUserId = userId,
                PublishedOn = DateTime.Now,
                IsActive = model.IsActive
            };

            await _postManagementService.CreateAsync(post, selectedFiles, model.CoverIndex);
            return RedirectToAction("Index");
        }

        [Authorize]
        public async Task<IActionResult> List()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var isAdmin = User.IsInRole("Admin");

            var posts = _postRepository.Posts;

            if (!isAdmin)
            {
                posts = posts.Where(x => x.AppUserId == userId);
            }

            return View(await posts.ToListAsync());
        }

        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");
            var post = await _postManagementService.GetPostForEditAsync(id.Value, currentUserId, isAdmin);

            if(post == null)
            {
                return Forbid();
            }

            var model = new PostCreateViewModel
            {
                PostId = post.PostId,
                Title = post.Title,
                Description = post.Description,
                Url = post.Url,
                Content = post.Content,
                IsActive = post.IsActive,
                CoverImagePath = post.CoverImagePath,
                Tags = post.Tags,
                ExistingImagePaths = post.Images.Select(i => i.ImagePath).ToList(),
                SelectedCoverImagePath = post.CoverImagePath
            };

            if (!string.IsNullOrWhiteSpace(post.CoverImagePath) && !model.ExistingImagePaths.Contains(post.CoverImagePath))
            {
                model.ExistingImagePaths.Insert(0, post.CoverImagePath);
            }

            ViewBag.Tags = _tagRepository.Tags.ToList();
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PostCreateViewModel model, int[] tagIds)
        {
            var selectedFiles = model.ImageFiles?.Where(f => f.Length > 0).ToList() ?? new List<IFormFile>();
            if (selectedFiles.Count > 1 && !model.CoverIndex.HasValue)
            {
                ModelState.AddModelError(nameof(model.CoverIndex), "Birden fazla yeni görsel yüklediğinizde kapak görselini seçmelisiniz.");
            }

            if (ModelState.IsValid)
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
                var isAdmin = User.IsInRole("Admin");

                var post = new Post
                {
                    PostId = model.PostId,
                    Title = model.Title,
                    Description = model.Description,
                    Url = model.Url,
                    Content = model.Content,
                    IsActive = model.IsActive
                };

                var updated = await _postManagementService.UpdateAsync(
                    post,
                    tagIds,
                    currentUserId,
                    isAdmin,
                    selectedFiles,
                    model.CoverIndex,
                    model.SelectedCoverImagePath);
                if (!updated)
                {
                    return Forbid();
                }

                return RedirectToAction("List");
            }
            ViewBag.Tags = _tagRepository.Tags.ToList();
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var isAdmin = User.IsInRole("Admin");
            var deleted = await _postManagementService.DeleteAsync(id, currentUserId, isAdmin);
            if (!deleted)
            {
                return Forbid();
            }

            return RedirectToAction("List");
        }

        [Authorize]
        public IActionResult CreateTag()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateTag(TagViewModel model)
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
    }
}
