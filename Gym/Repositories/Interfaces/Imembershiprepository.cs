using Gym.Entity;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces
{
    public interface Imembershiprepository:IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithMembersAndPlans(Expression<Func<Membership,bool>>?predicate=null,CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int id, DateTime now, CancellationToken ct = default);
        Task<Membership> AnyMembershipAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);


    }
}
