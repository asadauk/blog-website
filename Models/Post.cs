using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fitness_Info.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="the title is required")]

        public string Title { get; set; }
        [Required(ErrorMessage = "the content is required")]
        public string Content { get; set; }
        [Required(ErrorMessage = "the author is required")]
        public string Author { get; set; }
        [ValidateNever]
        public string FeatureImagePath { get; set; }
        [DataType(DataType.Date)]
        public DateTime PublishedDate { get; set; } = DateTime.Now;
        // navigation
        [ForeignKey("Category")]
        public int categoryId { get; set; }
        [ValidateNever]
        [DisplayName("Category")]
        public Category category { get; set; }
        [ValidateNever]
        public ICollection<Comment> Comments { get; set; }
    }
}
