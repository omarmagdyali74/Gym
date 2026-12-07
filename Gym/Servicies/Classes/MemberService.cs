using AutoMapper;
using Gym.Entity;
using Gym.Repositories.Interfaces;
using Gym.Servicies.Interfaces;
using Gym.ViewModels.Member;
using System.Reflection.Metadata.Ecma335;

namespace Gym.Servicies.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly Imembershiprepository _imembershiprepository;
        private readonly IMapper _mapper;
        public MemberService(IMemberRepository memberRepository, Imembershiprepository imembershiprepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
            _imembershiprepository = imembershiprepository;
            _mapper = mapper;
        }



        public async Task<IEnumerable<MemberViewModel>> GetallmembersAsync(CancellationToken ct = default)
        {
            var members=await _memberRepository.GetAllAsync(ct);

          var memberviewmodel=  _mapper.Map<IEnumerable<MemberViewModel>>(members);
          
            return memberviewmodel;
        }

        public async Task<MemberDeatailsviewmodel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
          var member= await _memberRepository.GetBYIDAsync(id, ct);
            if (member == null) return null;
          
            var memberDetails = _mapper.Map<MemberDeatailsviewmodel>(member);

            return memberDetails;
        }
        public async Task<Updatememberviewmodl> GetMembertoUpdate(int id, CancellationToken ct = default)
        {
          var member= await _memberRepository.AnyMemberAsync(m=>m.Id == id,ct:ct);
            if (member is null) return null;
            var Updatememberviewmodl = _mapper.Map<Updatememberviewmodl>(member);
       
            return Updatememberviewmodl;
        }
        public async Task<bool> CreateMemberAsync(Creatememberviewmodel Createmember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(m => m.Email == Createmember.Email)) return false;
            if (await _memberRepository.AnyAsync(m => m.phone == Createmember.Phone)) return false;
            //mapping
            var member = _mapper.Map<Member>(Createmember);
      
            var res = await _memberRepository.AddAsync(member,ct);

            if (res > 0) return true;
            else return false;
        }
        public async Task<bool> UpdateMemberAsync(int id, Updatememberviewmodl Updatedmember, CancellationToken ct = default)
        {
            var memberr = await _memberRepository.AnyMemberAsync(m => m.Id==id, true, ct);
            if (memberr is null) return false;
            if(await _memberRepository.AnyAsync(m=>m.Email==Updatedmember.Email&&m.Id!=id,ct))return false;
            if (await _memberRepository.AnyAsync(m => m.phone == Updatedmember.Phone && m.Id != id, ct)) return false;
            memberr.phone=Updatedmember.Phone;
            memberr.Email=Updatedmember.Email;
            memberr.address.City = Updatedmember.City;
            memberr.address.BuildingNumber = Updatedmember.Buildingnumber;
            memberr.address.Street=Updatedmember.Street;
         return await _memberRepository.UpdateAsync(ct)>0;
            

        }
        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member=await _memberRepository.AnyMemberAsync(m=>m.Id==id, true, ct);
            if (member is null) return false;
            if(await _imembershiprepository.AnyAsync(m=>m.Id==id&&m.EndDate>DateTime.Now)) return false;
            return await _memberRepository.DeleteASync(member)>0;
        }
    }
}
