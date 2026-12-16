using Gym.Entity;
using Gym.ViewModels.Trainer;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces
{
    public interface ITrainerRepository:IGenericRepository<Trainer>
    {
        Task<Trainer> GetTrainerByIdWihtSession(int id, CancellationToken ct = default);

    }
}
