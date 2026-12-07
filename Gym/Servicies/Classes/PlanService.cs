using Gym.Repositories.Classes;
using Gym.Repositories.Interfaces;
using Gym.Servicies.Interfaces;
using Gym.ViewModels.Plan;

namespace Gym.Servicies.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanrepository _Planrepository;
        private readonly Imembershiprepository _membershiprepository;
       public PlanService(IPlanrepository planrepository,Imembershiprepository imembershiprepository)
        {
            _Planrepository = planrepository;
            _membershiprepository = imembershiprepository;
        }

        async Task<IEnumerable<PlanViewModel>> IPlanService.GetallPlansAsync(CancellationToken ct)
        {
            var plans = await _Planrepository.GetAllAsync(ct);
            //Mapping

            var planviewmodel = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Durationdays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return planviewmodel;
        }




       async Task<EditPlanViewModel?> IPlanService.GetallPlansBYIDAsync(int id, CancellationToken ct)
        {
            var plan = await _Planrepository.GetBYIDAsync(id, ct);
            if (plan == null || !plan.IsActive) return null;
            
            var check = await _membershiprepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (check == true) return null;
          
            var planviewmodell = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Durataionsdays = plan.DurationDays,
                Price = plan.Price,
                PlanDescription = plan.Description

            };
            return planviewmodell;
        }

        async Task<bool> IPlanService.togglestatus(int id, CancellationToken ct)
        {
            var plan = await _Planrepository.GetBYIDAsync(id, ct);
            if (plan == null) return false;

            var check = await _membershiprepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (check == true) return false;
            plan.IsActive = !plan.IsActive;
            var res =await _Planrepository.UpdateAsync(ct);
            if (res > 0)
            {
                return true;
            }
            else return false;
        }

        async Task<bool> IPlanService.updateplanAsync(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            var planfromDb = await _Planrepository.GetBYIDAsync(id, ct);
            if (planfromDb == null || !planfromDb.IsActive)
            {
                return false;
            }
            var check = await _membershiprepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (check == true)
            {
                return false;
            }
            planfromDb.Description = plan.PlanDescription;
            planfromDb.DurationDays = plan.Durataionsdays;
            planfromDb.Price = plan.Price;
            var res = await _Planrepository.UpdateAsync(ct);
            if (res > 0)
            {
                return true;
            }else
                return false;
        }
    }
}
