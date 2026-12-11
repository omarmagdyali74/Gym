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

        public async Task<Membership> AnyMembershipAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
         return  await _Gymcontext.memberships.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMembersAndPlans(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            return predicate is null ?
                await _Gymcontext.memberships.AsNoTracking().Include(m => m.Member).Include(m => m.Plan).ToListAsync(ct)
                : await _Gymcontext.memberships.AsNoTracking().Include(m => m.Member).Include(m => m.Plan).Where(predicate).ToListAsync(ct);

        }

        public async Task<DateTime?> GetLatestEndDateAsync(int id, DateTime now, CancellationToken ct = default)
        {
           return await _Gymcontext.memberships.Where(m => m.MemberId == id && m.EndDate > now).MaxAsync(m => (DateTime?) m.EndDate, ct);
        }
    }
}
