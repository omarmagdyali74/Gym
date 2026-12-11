using Gym.Entity;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces
{
    public interface IPlanrepository:IGenericRepository<Plan>
    {
        Task<IEnumerable<Plan>> GetAllAsyncWithExpression(Expression<Func<Plan,bool>>predicate,CancellationToken ct = default);


    }
}
