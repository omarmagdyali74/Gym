using System.ComponentModel.DataAnnotations;

namespace Gym.ViewModels.Account
{
    public class LoginViewMdel
    {
        [Required(ErrorMessage ="Email is Required")]
        [EmailAddress(ErrorMessage ="Enter Vaild Email ")]
        public string Email {  get; set; }
        [Required(ErrorMessage = "Password is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name ="Remember Me")]
        public bool RememberMe { get; set; }
    }
}
