using Gym.ViewModels.Plan;

namespace Gym.Servicies.Interfaces
{
    public interface IPlanService
    {
       public Task<IEnumerable<PlanViewModel>> GetallPlansAsync(CancellationToken ct=default);
      public  Task< EditPlanViewModel?> GetallPlansBYIDAsync(int id,CancellationToken ct=default);
       public Task<bool> updateplanAsync(int id,EditPlanViewModel plan,CancellationToken ct=default);
        public Task<bool>togglestatus(int id,CancellationToken ct=default);
        
    }
}
