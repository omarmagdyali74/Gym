using Gym.Entity;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces
{
    public interface ISessionRepository:IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainersAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default);
        Task<Session> GetSessionByIdWithTrainer(int id, CancellationToken ct = default);
    }
}
