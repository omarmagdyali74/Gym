using Gym.Entity;
using Gym.Repositories.Interfaces;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Gym.Repositories.Classes
{
    public class Membershiprepository : Imembershiprepository
    {
        private readonly GymContext _Gymcontext;
        public Membershiprepository(GymContext gymcontext)
        {
            _Gymcontext = gymcontext;
        }

        public async Task <bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
          return await _Gymcontext.memberships.AnyAsync(predicate, ct);
        }
    }
}
