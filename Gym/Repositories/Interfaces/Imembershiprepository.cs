using Gym.Entity;
using System.Linq.Expressions;

namespace Gym.Repositories.Interfaces
{
    public interface Imembershiprepository
    {
        Task<bool>AnyAsync(Expression<Func<Membership,bool >>predicate,CancellationToken ct=default);
    }
}
