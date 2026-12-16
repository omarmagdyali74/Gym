using AutoMapper;
using Gym.Entity;
using Gym.Entity.Enums;
using Gym.Repositories.Interfaces;
using Gym.Servicies.Interfaces;
using Gym.ViewModels.Trainer;

namespace Gym.Servicies.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository,IMapper mapper)
        {
            _trainerRepository  = trainerRepository;
            _mapper=mapper;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel CreateTrainer, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(m => m.Email == CreateTrainer.Email)) return false;
            if (await _trainerRepository.AnyAsync(m => m.phone == CreateTrainer.Phone)) return false;
            var Trainer = _mapper.Map<Trainer>(CreateTrainer);
            var res = await _trainerRepository.AddAsync(Trainer, ct);
                if (res > 0) return true;
            else return false;
        }


        public async Task<IEnumerable<TrainerViewModel>> GetallTrainerAsync(CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetAllAsync(ct);
            var trainerviewmodel=_mapper.Map<IEnumerable<TrainerViewModel>>(trainer);
            return trainerviewmodel;
        }

        public async Task<TrainerDetailsViewModel> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer=await _trainerRepository.GetBYIDAsync(id,ct);
            if (trainer == null) return null;
            var TrainerDetails = _mapper.Map<TrainerDetailsViewModel>(trainer);
            return TrainerDetails;
        }

     

        public async Task<UpdateTrainerViewModel> GetUpdateTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer =await _trainerRepository.GetBYIDAsync(id, ct);
            if (trainer is null) return null;
            var updatetrainer=_mapper.Map<UpdateTrainerViewModel>(trainer);
            return (updatetrainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel updateTrainerViewModel, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetBYIDAsync(id, ct);
            if(trainer is null) return false;
            if(await _trainerRepository.AnyAsync(t=>t.Email== updateTrainerViewModel.Email&&t.Id!=id ,ct)) return false;
            if (await _trainerRepository.AnyAsync(t => t.phone == updateTrainerViewModel.Phone && t.Id != id, ct)) return false;
            trainer.Email= updateTrainerViewModel.Email;
            trainer.phone= updateTrainerViewModel.Phone;
            trainer.address.City = updateTrainerViewModel.City;
            trainer.address.Street = updateTrainerViewModel.Street;
            trainer.address.BuildingNumber = updateTrainerViewModel.Buildingnumber;
            trainer.Speciality = updateTrainerViewModel.Speciality;
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }
        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer =await _trainerRepository.GetTrainerByIdWihtSession(id, ct);
            if (trainer is null) return false;
            if(trainer.sessions!=null && trainer.sessions.Any())return false;
            return await _trainerRepository.DeleteASync(trainer, ct)>0;
        }

      
    }
}
