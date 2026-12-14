using AspNetCoreGeneratedDocument;
using AutoMapper;
using Gym.Entity;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Gym.Servicies.Interfaces;
using Gym.ViewModels.Plan;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{
    
    public class PlansController:Controller
    {
        private readonly IPlanService _planService;
        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }
        
        public async Task <IActionResult> Index(CancellationToken ct=default)
        {
           var planviewmodel=await _planService.GetallPlansAsync(ct);
            return View(planviewmodel);
        }



        [HttpGet]
        [Authorize(Roles ="SuperAdmin")]
        public async Task<IActionResult>Edit(int id,CancellationToken ct = default)
        {
          var planviewmodel=await _planService.GetallPlansBYIDAsync(id,ct);
            if(planviewmodel == null)
            {
                //Error message
                TempData["Error message"] = "This plan can't be updated";
                return RedirectToAction(nameof(Index));
            }
            
            return View(planviewmodel);


        }

        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task< IActionResult> Edit(int id,EditPlanViewModel plan,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan);
            var check =await _planService.updateplanAsync(id,plan, ct);
            if (check)
            {
                TempData["Success message"] = "this plan is updated";
                return RedirectToAction( nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "plan faild to updated");
                return View(plan);
            }

       
        }

        [Authorize(Roles = "SuperAdmin")]

        [HttpPost]
        public async Task<IActionResult>Toggelstatus(int id,CancellationToken ct=default)
        {
            var res=await _planService.togglestatus(id,ct);
            if (res)
            {
                TempData["Success message"] = "plan status change";

            }
            else
            {
           TempData ["Error message"] = "plan is not chnge!!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
