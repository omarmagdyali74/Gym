using Gym.Entity;
using Gym.Repositories.Interfaces;
using Gym.ViewModels.Trainer;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>,ITrainerRepository

    {
        private readonly GymContext _gymContext;
        public TrainerRepository(GymContext gymContext):base(gymContext) 
        {
            _gymContext = gymContext;   
        }

       

        public async Task<Trainer> GetTrainerByIdWihtSession(int id, CancellationToken ct = default)
        {
            return await _gymContext.Trainers.Include(t => t.sessions).FirstOrDefaultAsync(t => t.Id == id, ct);
        }
    }
}
