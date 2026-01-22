using System.ComponentModel.DataAnnotations;

namespace Fitness_Info.Models.ViewModels
{
    public class RegisterViewMod
    {
        [Required(ErrorMessage = "user name is required")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "user email is required")]
        [EmailAddress(ErrorMessage = "email must a proper format")]
        public string Email { get; set; }
        [Required(ErrorMessage = "user password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
