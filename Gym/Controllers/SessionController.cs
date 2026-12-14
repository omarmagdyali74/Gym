using Gym.Entity;
using Gym.Servicies.Classes;
using Gym.Servicies.Interfaces;
using Gym.ViewModels.Member;
using Gym.ViewModels.Session;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym.Controllers
{
    [Authorize(Roles = "SuperAdmin")]

    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;
       public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            var res=await _sessionService.GetAllSessionsAsync(ct);
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct=default)
        {
           ViewBag.Trainers=new SelectList( await _sessionService.GetTrainersForDropDownAsync(ct),"Id","Name");
            return  View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult>Create(CreateSessionViewModel model,CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var res=await _sessionService.CreateSessionAsync(model,ct);
                if (res)
                {
                    TempData["SuccessMessage"] = "Membership Added Successfully";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Can't Create This Session");
            }
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct), "Id", "Name");
            return View(model);

        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var res = await _sessionService.GetDetailsAsync(id, ct);
            if (res is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction("Index");
            }
            return View(res);
        }

        [HttpGet]
        public async Task<IActionResult>Edit(int id,CancellationToken ct=default)
        {
            var session=await _sessionService.GetSessionByIdToEdit(id,ct);
            if (session is null)
            {
                TempData["Error message"] = "This Session can't be updated";
                return RedirectToAction(nameof(Index));
            } 

            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct), "Id", "Name");
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult>Edit(int id,EditSessionViewModel editSessionViewModel,CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct), "Id", "Name");
                return View(editSessionViewModel);
            }
            var res=await _sessionService.UpdateSessionAsync(id, editSessionViewModel, ct);
            if (res == false)
            {
                ModelState.AddModelError(string.Empty, "Updated is faild!!");
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct), "Id", "Name");
                return View(editSessionViewModel);
            }
            else
            {
                TempData["SuccessMessage"] = "Update is Successfully";
               return RedirectToAction(nameof(Details), new {id=id});
            }
        }

        [HttpGet]
        public async Task<IActionResult>Delete(int id,CancellationToken ct=default)
        {
            var res=await _sessionService.GetSessionToDeleteAsync(id, ct);
            if (res == null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction("Index");
            }
            return View(res);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken ct=default)
        {
            var res=await _sessionService.DeleteSessionAsync(id, ct);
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
    }
}
