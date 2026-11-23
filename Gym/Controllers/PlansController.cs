using Gym.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym.Controllers
{
    public class PlansController:Controller
    {
        public async Task <IActionResult> Index()
        {
           using GymContext context = new GymContext();
            var plans= await context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
