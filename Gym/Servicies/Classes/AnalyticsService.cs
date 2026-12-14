using Gym.Repositories.Interfaces;
using Gym.Servicies.Interfaces;
using Gym.ViewModels.Analytics;

namespace Gym.Servicies.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IPlanrepository _planrepository;
        private readonly Imembershiprepository _membershipRepository;

        public AnalyticsService(IMemberRepository memberRepository,ISessionRepository sessionRepository,ITrainerRepository trainerRepository,IPlanrepository planrepository,Imembershiprepository membershiprepository) 
        {
            _memberRepository = memberRepository;
            _membershipRepository = membershiprepository;   
            _planrepository = planrepository;
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;

        }

        public async Task<AnalyticsViewModel> GetAllAsync(CancellationToken ct = default)
        {
            return new AnalyticsViewModel()
            {
                TotalMembers = await _memberRepository.CountAsync(null, ct),
                ActiveMembers = await _memberRepository.CountAsync(m => m.plans.Any(p => p.EndDate > DateTime.Now), ct),
                TotalTrainers = await _memberRepository.CountAsync(null, ct),
                ActivePlans = await _planrepository.CountAsync(p => p.IsActive == true, ct),
                UpComingSession=await _sessionRepository.CountAsync(s=>s.StartDate>DateTime.Now, ct),
                CompleteSession=await _sessionRepository.CountAsync(s=>s.EndDate<DateTime.Now,ct),
                OngoingSession=await _sessionRepository.CountAsync(s=>s.StartDate<=DateTime.Now&&s.EndDate>DateTime.Now , ct),

            };
        }
    }
}
