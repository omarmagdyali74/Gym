using Gym.Entity;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces
{
    public interface Imembershiprepository:IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithMembersAndPlans(Expression<Func<Membership,bool>>?predicate=null,CancellationToken ct = default);
    }
}
