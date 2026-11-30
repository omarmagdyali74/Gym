using Gym.Entity;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Text;

namespace Gym.Repositories.Classes
{
    public class Planrepository : IPlanrepository
    {
        private readonly GymContext _context;
        public Planrepository(GymContext context)
        {
           _context = context;
        }

        public async Task<IEnumerable<Plan>> Getall(CancellationToken ct = default)
        {
           return await _context.Plans.AsNoTracking().ToListAsync(ct);  
        }

        public async Task<Plan?> GetById(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync(id, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
          return await _context.SaveChangesAsync(ct);
          
        }
    }
}
