using Gym.Repositories.Interfaces;
using Gym.ViewModels.Member;

namespace Gym.Servicies.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetallmembersAsync(CancellationToken ct = default);
        Task<MemberDeatailsviewmodel> GetMemberDetailsAsync(int id,CancellationToken ct = default);
        Task<bool>CreateMemberAsync(Creatememberviewmodel Createmember,CancellationToken ct=default);
    }
}
