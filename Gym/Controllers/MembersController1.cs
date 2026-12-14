using Gym.Servicies.Interfaces;
using Gym.ViewModels.Member;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Matching;

namespace Gym.Controllers
{
    [Authorize]
    public class MembersController : Controller
    {
       private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;
       public MembersController(IMemberService memberService,IAttachmentService attachmentService)    
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
            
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
        [HttpGet]
        public async Task<IActionResult>Edit(int id,CancellationToken ct=default)
        {
           var member=await _memberService.GetMembertoUpdate(id,ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction("Index");
            }
            return View(member);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult>Edit(int id,Updatememberviewmodl updatememberviewmodl,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View (updatememberviewmodl);
            var res=await _memberService.UpdateMemberAsync(id,updatememberviewmodl, ct);
            if (res == false)
            {
                ModelState.AddModelError(string.Empty, "Updated is faild!!");
                return View(updatememberviewmodl);
            }
            else
            {
                TempData["Success message"] = "Updated is Successfully";
                return RedirectToAction(nameof(Details), new {id=id});
            }
        }

        [HttpGet]
        public async Task<IActionResult>Delete(int id,CancellationToken ct=default)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction("Index");
            }
            return View(member);

                   
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult>DeleteConfirmation(int id,CancellationToken ct=default)
        {
            var res = await _memberService.DeleteMemberAsync(id, ct);
            if (res)
            {
                TempData["SuccessMessage"] = "Delete is Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Delete is Faild!!";
                return RedirectToAction("Index");
            }

        }

        public async Task<IActionResult>Picture(int memberid,CancellationToken ct = default)
        {
            var photo=await _memberService.GetMemberPhotoAsync(memberid, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
            var file = _attachmentService.GetFile(photo, "MembersPhotos");
            if (file is null) return NotFound();
            return File(file.Value.stream, file.Value.ContentType);

        }
    }
}
