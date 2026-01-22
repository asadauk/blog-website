using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fitness_Info.Models
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="the user name is required")]
        public string UserName { get; set; }
        public DateTime CommentDate { get; set; }
        [Required]
        public string Content { get; set; }
        // navigation
        [ForeignKey("Post")]
        public int PostId { get; set; }
       
        public Post Post { get; set; }

    }
}
