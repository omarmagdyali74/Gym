using AutoMapper;
using Gym.Entity;
using Gym.Repositories.Interfaces;
using Gym.Servicies.Interfaces;
using Gym.ViewModels.Memberships;

namespace Gym.Servicies.Classes
{
    public class MembershipsService : IMembershipsService
    {
        private readonly Imembershiprepository _membershipsService;
        private readonly IMapper _mapper;
        public MembershipsService(Imembershiprepository membershiprepository,IMapper mapper)
        {
            _membershipsService = membershiprepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MembershipsViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var membership = await _membershipsService.GetAllMembershipsWithMembersAndPlans(ct: ct);
           var membershipsViewModels= _mapper.Map<IEnumerable< MembershipsViewModel>>(membership);
            return membershipsViewModels;
        }
    }
}
