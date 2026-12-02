using Gym.Entity;
using Gym.Repositories.Interfaces;
using Gym.Servicies.Interfaces;
using Gym.ViewModels.Member;

namespace Gym.Servicies.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(Creatememberviewmodel Createmember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(m => m.Email == Createmember.Email)) return false;
            if (await _memberRepository.AnyAsync(m => m.phone == Createmember.Phone)) return false;
            //mapping
            var member = new Member()
            {
                Name = Createmember.Name,
                phone = Createmember.Phone,
                Email = Createmember.Email,
                DateOfBirth=Createmember.Dob,
                gender=Createmember.Gender,
                address =new Address()
                {
                    BuildingNumber=Createmember.Buildingnumber,
                    Street = Createmember.Street,
                    City    = Createmember.City,
                    
                }

            };
          var res= await _memberRepository.AddAsync(member,ct);

            if (res > 0) return true;
            else return false;
        }

        public async Task<IEnumerable<MemberViewModel>> GetallmembersAsync(CancellationToken ct = default)
        {
            var members=await _memberRepository.GetallmembersAsync(ct);
          var memberviewmodel=  members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Gender = m.gender.ToString(),
                phone = m.phone,
                Email=m.Email
            });
            return memberviewmodel;
        }

        public async Task<MemberDeatailsviewmodel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
          var member= await _memberRepository.GetmembersBYIDAsync(id, ct);
            if (member == null) return null;
            var memberDetails = new MemberDeatailsviewmodel(){
                Id = member.Id,
                Name = member.Name,
                DOb = member.DateOfBirth.ToString(),
                phone = member.phone,
                Email=member.Email,
                Gender=member.gender.ToString(),
                Address = $"{member.address.BuildingNumber} - {member.address.Street} - {member.address.City}"
            };
            return memberDetails;
        }
      
    }
}
