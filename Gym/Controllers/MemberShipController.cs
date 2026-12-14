using Gym.Servicies.Interfaces;
using Gym.ViewModels.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym.Controllers
{
    [Authorize]
    public class MemberShipController : Controller
    {
        private readonly IMembershipsService _membershipService;

        public MemberShipController(IMembershipsService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            var membership=await _membershipService.GetAllMembershipsAsync(ct);
            return View(membership);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int ?id,CancellationToken ct=default)
        {
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            return View(new CreateMembershipViewModel() { MemberId=id??0,StartDate=DateTime.Today});
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task <IActionResult> Create(CreateMembershipViewModel createMembershipView,CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
               var res=await _membershipService.CreateMembershipAsync(createMembershipView, ct);
                if (res)
                {
                    TempData["SuccessMessage"] = "Membership Added Successfully";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Can't Created this Membership");

            }
                ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
                ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
                return View(createMembershipView);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult>Cancel(int id,CancellationToken ct = default)
        {
           var res= await _membershipService.CancelMembershipAsync(id, ct);
            if (res)
            {
                TempData["SuccessMessage"] = "Membership Cancled";

            }
            else
            {
                TempData["ErrorMessage"] = "Can't Cancel this Membership";

            }
            return RedirectToAction("Index");
        }
    }
}
