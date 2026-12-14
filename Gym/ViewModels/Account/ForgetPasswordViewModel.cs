using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels.Account
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Enter Vaild Email ")]
        public string Email { get; set; }
    }
}
