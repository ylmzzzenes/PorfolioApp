using PortfolioApp.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace PortfolioApp.ViewModels
{
    public class PostCreateViewModel
    {
        
            public int PostId { get; set; }
            [Required]
            [Display(Name = "Başlık")]
            public string? Title { get; set; }

            [Required]
            [Display(Name = "Açıklama ")]
            public string? Description { get; set; }

            [Required]
            [Display(Name = "İçerik ")]
            public string? Content { get; set; }

            [Required]
            [Display(Name = "Url ")]
            public string? Url { get; set; }
            public string? CoverImagePath { get; set; }
            public List<IFormFile>? ImageFiles { get; set; }
            public List<string> ExistingImagePaths { get; set; } = new();
            public int? CoverIndex { get; set; }
            public string? SelectedCoverImagePath { get; set; }
            public bool IsActive { get; set; }
            public List<Tag> Tags { get; set; } = new();
           

    }
}
