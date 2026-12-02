using Gym.Entity;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetallmembersAsync(CancellationToken ct = default);
       Task<Member> GetmembersBYIDAsync(int id, CancellationToken ct = default);
        Task<int>AddAsync(Member member,CancellationToken ct=default);
        Task<bool> AnyAsync(Expression<Func<Member,bool>>predicate, CancellationToken ct = default);
    }
}
