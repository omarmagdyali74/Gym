using Gym.Servicies.Interfaces;
using Gym.ViewModels.Member;
using Gym.ViewModels.Trainer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym.Controllers
{
        [Authorize(Roles ="SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;
        public TrainerController(ITrainerService trainerService)
        {
            _trainerService= trainerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            var Trainers =await _trainerService.GetallTrainerAsync(ct);
            return View(Trainers);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]


        public async Task<IActionResult>Create(CreateTrainerViewModel createTrainerViewModel ,CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(createTrainerViewModel);
            }
            var res =await _trainerService.CreateTrainerAsync(createTrainerViewModel, ct);
            if (res == false)
            {
                ModelState.AddModelError(string.Empty, "Email or Phone already exist");
                return View(createTrainerViewModel);

            }
            else
            {
                TempData["SuccessMessage"] = "Trainer Created Successfully";
                return RedirectToAction(nameof(Index));
            }
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }
        [HttpGet]
        public async Task<IActionResult>Edit(int id, CancellationToken ct = default)
        {
            var res=await _trainerService.GetUpdateTrainerAsync(id, ct);
            if (res is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction("Index");
            }
            return View(res);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult>Edit(int id,UpdateTrainerViewModel updateTrainerView, CancellationToken ct = default)
        {
            if(!ModelState.IsValid)
            {
                return View(updateTrainerView);
            }
           var res= await _trainerService.UpdateTrainerAsync(id, updateTrainerView, ct);
            if (res == false)
            {

                ModelState.AddModelError(string.Empty, "Updated is faild!!");
                return View(updateTrainerView);
            }
            else
            {
                TempData["SuccessMessage"] = "Updated is Successfully";
                return RedirectToAction(nameof(Details), new { id = id });
            }
        }
        [HttpGet]
        public async Task<IActionResult>Delete(int id,CancellationToken ct =default)
        {
            var Trainer=await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (Trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction("Index");
            }
            return View(Trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        [ActionName("Delete")]
        public async Task<IActionResult>DeleteConfirm(int id,CancellationToken ct = default)
        {
          var res= await _trainerService.DeleteTrainerAsync(id, ct);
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
