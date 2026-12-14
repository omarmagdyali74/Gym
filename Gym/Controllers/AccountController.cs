using Gym.Entity.Identity;
using Gym.Servicies.Interfaces;
using Gym.ViewModels;
using Gym.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Gym.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager,IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }
        [HttpGet]
        [AllowAnonymous]
        public  IActionResult Login()
        {
            return View();
        }
        [HttpPost,AutoValidateAntiforgeryToken,AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewMdel login)
        {
            if(! ModelState.IsValid)return View(login);
           var user=await  _userManager.FindByEmailAsync(login.Email);
            if(user is not null)
            {
             var result=  await  _signInManager.PasswordSignInAsync(user, login.Password, login.RememberMe, true);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "Account Locked Try Again later");
                    return View(login);
                }
            }
            ModelState.AddModelError(string.Empty, "Invaild Email Or Password");
            return View(login);
        }
        [HttpPost,AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        [HttpGet,AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if(!ModelState.IsValid) return View(model);
           var user=await _userManager.FindByEmailAsync(model.Email);

            if (user != null)
            {
                //genratelink
                var _token =await _userManager.GeneratePasswordResetTokenAsync(user);
               var link= Url.Action("ResetPassword", "Account", new { email=model.Email,token=_token},Request.Scheme);
                //sendemail
                await _emailService.SendEmailAsync(new EmailHelper.Email
                {
                    To = model.Email,
                    Subject = "Reset Your Password",
                    Body = EmailHelper.EmaiTemplet.ResetPassword(user.FirstName, link)

                });

            }
            return RedirectToAction("CheckYourInbox");
            
        }
        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ResetPassword(string email,string token)
        {
            if (email == null || token == null) return BadRequest();
            return View(new ResetPasswordViewModel { Email=email,Token=token});
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
          var user=  await _userManager.FindByEmailAsync(model.Email);
            if (user is null) return RedirectToAction("Login");
          var res= await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (res.Succeeded)
            {
                TempData["SuccessMessage"] = "Password changed -- please login";
                return RedirectToAction("Login");
            }
            foreach (var err in res.Errors)
            {
                ModelState.AddModelError(string.Empty, err.Description);
            }
            return View(model);
        }

    }
}
