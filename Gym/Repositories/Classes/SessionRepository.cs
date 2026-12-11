using Gym.Entity;
using Gym.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;

namespace Gym.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymContext _Gymcontext;



        public SessionRepository(GymContext gymContext) : base(gymContext)
        {
            _Gymcontext = gymContext;
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainersAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default)
        {
            return predicate is null?
                await _Gymcontext.Sessions.AsNoTracking().Include(s=>s.Trainer).ToListAsync(ct)
            :  await _Gymcontext.Sessions.AsNoTracking().Include(s=>s.Trainer).Where(predicate).ToListAsync(ct);
        }

       

        public async Task<Session> GetSessionByIdWithTrainer(int id, CancellationToken ct = default)
        {
          return  await _Gymcontext.Sessions.AsNoTracking().Include(s => s.Trainer).FirstOrDefaultAsync(s=>s.Id==id, ct);
        }
    }
}
