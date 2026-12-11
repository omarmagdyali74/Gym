using AutoMapper;
using Gym.Entity;
using Gym.Repositories.Interfaces;
using Gym.Servicies.Interfaces;
using Gym.ViewModels.Memberships;

namespace Gym.Servicies.Classes
{
    public class MembershipsService : IMembershipsService
    {
        private readonly Imembershiprepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanrepository _planRepository;


        private readonly IMapper _mapper;
        public MembershipsService(Imembershiprepository membershiprepository,IMemberRepository memberRepository,IPlanrepository planrepository,IMapper mapper)
        {
            _membershipRepository = membershiprepository;
            _memberRepository = memberRepository;
           _planRepository = planrepository; 
            _mapper = mapper;
        }

        public async Task<bool> CancelMembershipAsync(int memberid, CancellationToken ct = default)
        {
            var membership=await _membershipRepository.AnyMembershipAsync(mp=>mp.MemberId==memberid&&mp.EndDate>DateTime.Now);
            if(membership is null)return false;
            if (membership.StartDate > DateTime.Now)
            {
                return await _membershipRepository.DeleteASync(membership,ct)>0;
            }
            else
            {
             membership.EndDate= DateTime.Now;
                return await _membershipRepository.UpdateAsync(ct)>0;
            }
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembershipView, CancellationToken ct = default)
        {
            if(!await _memberRepository.AnyAsync(m=>m.Id==createMembershipView.MemberId))return false;
            var plan = await _planRepository.GetBYIDAsync(createMembershipView.PlanId, ct);
            if(plan == null||plan.IsActive==false) return false;
            var startdate = createMembershipView.StartDate ?? DateTime.Now;
            if(startdate < DateTime.Now.Date) return false;

            var latestdate = await _membershipRepository.GetLatestEndDateAsync(createMembershipView.MemberId, DateTime.Now, ct);
                if (latestdate.HasValue && latestdate.Value > startdate)
                startdate= latestdate.Value;
            var membership = new Membership()
            {
                PlanId = createMembershipView.PlanId,
                MemberId = createMembershipView.MemberId,
                StartDate = startdate,
                EndDate = startdate.AddDays(plan.DurationDays)
                

            };
          return await _membershipRepository.AddAsync(membership,ct)>0;
            
        }

        public async Task<IEnumerable<MembershipsViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var membership = await _membershipRepository.GetAllMembershipsWithMembersAndPlans(ct: ct);
           var membershipsViewModels= _mapper.Map<IEnumerable< MembershipsViewModel>>(membership);
            return membershipsViewModels;
        }

        public async Task<IEnumerable<MembersSelectViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var Member =await _memberRepository.GetAllAsync(ct);
          var res=  _mapper.Map<IEnumerable<MembersSelectViewModel>>(Member);
            return (res);
        }

        public async Task<IEnumerable<PlanSelectViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans=await _planRepository.GetAllAsyncWithExpression(p=>p.IsActive==true ,ct);
          var res=  _mapper.Map<IEnumerable< PlanSelectViewModel>>(plans);
            return (res);
        }
    }
}
