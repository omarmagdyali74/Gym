using Gym.Entity;
using Gym.Repositories.Interfaces;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Gym.Repositories.Classes
{
    public class Membershiprepository : GenericRepository<Membership> ,Imembershiprepository
    {
        private readonly GymContext _Gymcontext;
        public Membershiprepository(GymContext gymcontext):base(gymcontext) 
        {
            _Gymcontext = gymcontext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMembersAndPlans(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            return predicate is null ?
                await _Gymcontext.memberships.AsNoTracking().Include(m => m.Member).Include(m => m.Plan).ToListAsync(ct)
                : await _Gymcontext.memberships.AsNoTracking().Include(m => m.Member).Include(m => m.Plan).Where(predicate).ToListAsync(ct);

        }
    }
}
