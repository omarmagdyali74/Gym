using Gym.Entity;
using Gym.ViewModels.Member;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {
       
        Task<Member>AnyMemberAsync(Expression<Func<Member,bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<Member?>GetMemberByIdWithCurrentOrUpcomingMembershipAsybc(int memberId,DateTime now,CancellationToken ct=default);
        Task<string?> GetPhoteAsync(int MemberId, CancellationToken ct = default);
    }
}
