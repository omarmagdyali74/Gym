using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage ="New Password is Required")]
        [Display(Name = "New Password")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }
        public string Email { get; set; }
        public string Token { get; set; }
        [Required(ErrorMessage = "Confirm Password is Required")]
        [Display(Name = "Confirm Password")]
        [DataType(DataType.Password)]
        [Compare("NewPassword",ErrorMessage ="Password don't match")]

        public string ConfirmPassword { get; set; }

    }
}
