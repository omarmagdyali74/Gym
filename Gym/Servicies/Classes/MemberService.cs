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
        private readonly IAttachmentService _attachmentService;
        public MemberService(IMemberRepository memberRepository, Imembershiprepository imembershiprepository,IMapper mapper,IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _imembershiprepository = imembershiprepository;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }



        public async Task<IEnumerable<MemberViewModel>> GetallmembersAsync(CancellationToken ct = default)
        {
            var members=await _memberRepository.GetAllAsync(ct);

          var memberviewmodel=  _mapper.Map<IEnumerable<MemberViewModel>>(members);
          
            return memberviewmodel;
        }

        public async Task<MemberDeatailsviewmodel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
          var member= await _memberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipAsybc(id,DateTime.Now ,ct);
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
            //upoloadphoto
            using var filestram=Createmember.PhotoFile.OpenReadStream();
          var photoname=await  _attachmentService.UploadAsync(filestram, Createmember.PhotoFile.FileName, "MembersPhotos", ct);
            if(string.IsNullOrEmpty(photoname)) return false;

            //mapping
            var member = _mapper.Map<Member>(Createmember);
            member.Phote=photoname;
      
            var res = await _memberRepository.AddAsync(member,ct)>0;

            if (res == false)
            {
                _attachmentService.Delete(member.Phote, "MembersPhotos" );
            }
            return res;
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
            if(await _imembershiprepository.AnyAsync(m=>m.MemberId==id&&m.EndDate>DateTime.Now)) return false;
            var res= await _memberRepository.DeleteASync(member)>0;
            if(res&&member.Phote is not null)
            {
                _attachmentService.Delete(member.Phote, "MembersPhotos");
            }
            return res;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberid, CancellationToken ct = default)
        {
          return await _memberRepository.GetPhoteAsync(memberid, ct);
        }
    }
}
