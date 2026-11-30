using Gym.Entity;
using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Gym.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{
    public class PlansController:Controller
    {
        private readonly IPlanrepository _Planrepository;
        private readonly Imembershiprepository _membershiprepository;
        public PlansController(IPlanrepository planrepository, Imembershiprepository membershiprepository   )
        {
            _Planrepository = planrepository;
            _membershiprepository = membershiprepository;
        }
        public async Task <IActionResult> Index(CancellationToken ct=default)
        {
         var plans=await _Planrepository.Getall(ct);
            //Mapping

            var planviewmodel = plans.Select(p => new PlanViewModel
            {
                Id=p.Id,
                Name=p.Name,
                Description=p.Description,
                Durationdays=p.DurationDays,
                Price=p.Price,
                IsActive=p.IsActive
            });
            return View(planviewmodel);
        }

        [HttpGet]
        public async Task<IActionResult>Edit(int id,CancellationToken ct = default)
        {
           var plan= await _Planrepository.GetById(id,ct);
            if (plan == null || !plan.IsActive)
            {
               return RedirectToAction(nameof(Index));
            }
            var check =await _membershiprepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (check == true)
            {
               return RedirectToAction(nameof(Index));
            }

            var planviewmodel = new EditPlanViewModel()
            {
                PlanName=plan.Name,
                Durataionsdays=plan.DurationDays,
                Price=plan.Price,
                PlanDescription=plan.Description

            };
            return View(planviewmodel);


        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task< IActionResult> Edit(int id,EditPlanViewModel plan,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan);

            var planfromDb = await _Planrepository.GetById(id, ct);
            if (planfromDb == null || !planfromDb.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var check = await _membershiprepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (check == true)
            {
               return RedirectToAction(nameof(Index));
            }
            planfromDb.Description= plan.PlanDescription;
            planfromDb.DurationDays= plan.Durataionsdays;
            planfromDb.Price= plan.Price;
           var res= await _Planrepository.UpdateAsync(ct);
            if (res > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Faild saving!");
            return View(plan);
        }

    }
}
