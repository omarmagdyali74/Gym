using AutoMapper;
using Gym.Entity;
using Gym.Repositories.Interfaces;
using Gym.Servicies.Interfaces;
using Gym.ViewModels.Session;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.InteropServices;

namespace Gym.Servicies.Classes
{
    public class SessionService:ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepository,ITrainerRepository trainerRepository,IMapper mapper)

        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel createSessionViewModel, CancellationToken ct = default)
        {
            if (!await _trainerRepository.AnyAsync(t => t.Id == createSessionViewModel.TrainerId)) return false; 
            if (createSessionViewModel.StartDate < DateTime.Now.Date) return false;
            if (createSessionViewModel.EndDate < createSessionViewModel.StartDate) return false;
            var session = new Session()
            {
                Capacity = createSessionViewModel.Capacity,
                TrainerID = createSessionViewModel.TrainerId,
                Description = createSessionViewModel.Description,
                StartDate = createSessionViewModel.StartDate,
                EndDate = createSessionViewModel.EndDate

            };
            return await _sessionRepository.AddAsync(session,ct)>0;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessionsWithTrainersAsync(ct:ct);
            var sessionviewmodel=_mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            return  sessionviewmodel;

        }

        public async Task<SessionDetailsViewModel> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var session=await _sessionRepository.GetSessionByIdWithTrainer(id,ct);
            if (session == null) return null;
            var sessionDetails= _mapper.Map<SessionDetailsViewModel>(session);
            return sessionDetails;
        }


        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var trainers=await _trainerRepository.GetAllAsync(ct);
            var trainerselectviewmodel = _mapper.Map<IEnumerable< TrainerSelectViewModel>>(trainers);
            return trainerselectviewmodel;
        }

        public async Task<EditSessionViewModel> GetSessionByIdToEdit(int id, CancellationToken ct = default)
        {
            var res=await _sessionRepository.GetBYIDAsync(id,ct);

            if (res is null) return null;
            if (res.StartDate > DateTime.Now)
            {
                var sessionmodel = new EditSessionViewModel()
                {
                    Description = res.Description,
                    EndDate = res.EndDate,
                    StartDate = res.StartDate,
                    TrainerId = res.TrainerID

                };
                return sessionmodel;
            }
            else return null;

        }
        public async Task<bool> UpdateSessionAsync(int id, EditSessionViewModel editSessionViewModel, CancellationToken ct = default)
        {
          var session=await _sessionRepository.GetBYIDAsync( id, ct);
            if (session is null) return false;
            if(session.StartDate > DateTime.Now)
            {
                session.Description = editSessionViewModel.Description;
                session.EndDate = editSessionViewModel.EndDate;
                session.StartDate = editSessionViewModel.StartDate;
                session.TrainerID = editSessionViewModel.TrainerId;
               return await _sessionRepository.UpdateAsync(ct)>0;
            }else return false;
        }

        public async Task<SessionViewModel> GetSessionToDeleteAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionByIdWithTrainer(id, ct);
            if (session == null) return null;
            if (session.StartDate > DateTime.Now)
            {
                var deletesessionviewmodel = new SessionViewModel()
                {
                    Id=session.Id,
                    Description = session.Description,
                    EndDate = session.EndDate,
                    StartDate = session.StartDate,
                    TrainerName = session.Trainer.Name
                };
                return deletesessionviewmodel;
            }
            else return null;
        }

        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetBYIDAsync(id, ct);
            if (session == null) return false;
            if (session.StartDate > DateTime.Now)
            {
                return await _sessionRepository.DeleteASync(session, ct) > 0;
            }
            else return false;
        }
    }
}
