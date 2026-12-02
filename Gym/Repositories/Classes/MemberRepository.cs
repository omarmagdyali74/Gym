using Gym.Entity;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repositories.Classes
{
    public class MemberRepository : IMemberRepository

    {
        private readonly GymContext _context;
      public  MemberRepository(GymContext context)
        {
            _context = context;
        }
        private async Task<int> SaveAsync(CancellationToken ct=default)
        {
            try
            {
               return await _context.SaveChangesAsync();
            }
            catch (DbUpdateException e)
            {
                Console.WriteLine(e);
                return 0;
            }
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _context.Members.Add(member);
            return await SaveAsync(ct);
            
        }

        public async Task<IEnumerable<Member>> GetallmembersAsync(CancellationToken ct = default)
        {
           return await _context.Members.AsNoTracking().ToListAsync();
        }

        public async Task<Member> GetmembersBYIDAsync(int id, CancellationToken ct = default)
        {
            return await _context.Members.FindAsync(id,ct);
        }

        public  async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
           return await _context.Members.AnyAsync(predicate, ct);
        }
    }
}
