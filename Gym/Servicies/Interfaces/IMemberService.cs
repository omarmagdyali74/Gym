using Gym.Repositories.Interfaces;
using Gym.ViewModels.Member;

namespace Gym.Servicies.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetallmembersAsync(CancellationToken ct = default);
        Task<MemberDeatailsviewmodel> GetMemberDetailsAsync(int id,CancellationToken ct = default);
        Task<Updatememberviewmodl> GetMembertoUpdate(int id,CancellationToken ct=default);
        Task<bool>CreateMemberAsync(Creatememberviewmodel Createmember,CancellationToken ct=default);
        Task<bool>UpdateMemberAsync(int id ,Updatememberviewmodl member,CancellationToken ct=default);
        Task<bool>DeleteMemberAsync(int id,CancellationToken ct=default);
        Task<string?>GetMemberPhotoAsync(int memberid,CancellationToken ct=default);
    }
}
