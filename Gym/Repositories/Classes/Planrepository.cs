using Gym.Entity;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Text;
using System.Linq.Expressions;

namespace Gym.Repositories.Classes
{
    public class Planrepository : GenericRepository<Plan> ,IPlanrepository
    {
        private readonly GymContext _context;
        public Planrepository(GymContext context):base(context) 
        {
           _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllAsyncWithExpression(Expression<Func<Plan, bool>> predicate, CancellationToken ct = default)
        {
            return predicate is null?
                await _context.Plans.AsNoTracking().ToListAsync(ct):
                await _context.Plans.AsNoTracking().Where(predicate).ToListAsync(ct);
        }
    }
}
