using Gym.Entity;

namespace Gym.Repositories.Interfaces
{
    public interface IPlanrepository
    {
        Task<IEnumerable<Plan>> Getall(CancellationToken ct = default);
        Task<Plan?> GetById(int id, CancellationToken ct = default);
        Task <int> UpdateAsync(CancellationToken ct = default);
      
    }
}
