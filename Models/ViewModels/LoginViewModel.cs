using System.ComponentModel.DataAnnotations;

namespace Fitness_Info.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "user email is required")]
        [EmailAddress(ErrorMessage = "email must a proper format")]
        public string Email { get; set; }
        [Required(ErrorMessage = "user password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
