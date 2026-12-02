using Gym.Servicies.Interfaces;
using Gym.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Matching;

namespace Gym.Controllers
{
    public class MembersController : Controller
    {
       private readonly IMemberService _memberService;
       public MembersController(IMemberService memberService)    
        {
            _memberService = memberService;
        }

        public async Task< IActionResult >Index(CancellationToken ct=default)
        {
         var res=   await _memberService.GetallmembersAsync(ct);
            return View(res);
        }
        public async Task<IActionResult>Details(int id,CancellationToken ct=default)
        {
            var res=await _memberService.GetMemberDetailsAsync(id,ct);
            if (res is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
              return  RedirectToAction("Index");
            }
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(Creatememberviewmodel creatememberviewmodel,CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View (creatememberviewmodel);
            }
           var res= await _memberService.CreateMemberAsync(creatememberviewmodel, ct);
            if (res==false)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone already exist");
                return View (creatememberviewmodel);

            }
            else
            {
                TempData["SuccessMessage"] = "Member Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            
        }
    }
}
