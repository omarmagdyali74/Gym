using Gym.ViewModels.Member;
using Gym.ViewModels.Trainer;

namespace Gym.Servicies.Interfaces
{
    public interface ITrainerService
    {
        public Task<IEnumerable<TrainerViewModel>> GetallTrainerAsync(CancellationToken ct = default);
      public  Task<bool> CreateTrainerAsync(CreateTrainerViewModel CreateTrainer, CancellationToken ct = default);
       public Task<TrainerDetailsViewModel>GetTrainerDetailsAsync(int id, CancellationToken ct = default);
       public Task<UpdateTrainerViewModel>GetUpdateTrainerAsync(int id, CancellationToken ct = default);
        public Task<bool>UpdateTrainerAsync(int id,UpdateTrainerViewModel updateTrainerViewModel, CancellationToken ct = default);
        public Task<bool> DeleteTrainerAsync(int id,CancellationToken ct=default);

    }
}
