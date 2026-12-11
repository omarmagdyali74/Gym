using Gym.Entity;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repositories.Classes
{
    public class MemberRepository :GenericRepository<Member>, IMemberRepository

    {
        private readonly GymContext _context;
      public  MemberRepository(GymContext context):base(context) 
        {
            _context = context;
        }
       

       
      

        public async Task<Member> AnyMemberAsync(Expression<Func<Member,bool>> predicate,bool tracking=false, CancellationToken ct = default)
        {
            return tracking ?
            await _context.Members.FirstOrDefaultAsync(predicate, ct) 
          : await _context.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct);
            
        }

        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsybc(int memberId,DateTime now ,CancellationToken ct = default)
        {
           return await _context.Members.AsNoTracking().Include(m => m.plans.Where(mp => mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1)).ThenInclude(mp => mp.Plan)
                  .FirstOrDefaultAsync(m=>m.Id== memberId, ct);

        }

        public async Task<string?> GetPhoteAsync(int MemberId, CancellationToken ct = default)
        {
         return await _context.Members.AsNoTracking().Where(m => m.Id == MemberId).Select(m => m.Phote).FirstOrDefaultAsync();
        }
    }
}
