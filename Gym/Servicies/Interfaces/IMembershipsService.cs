using Gym.ViewModels.Memberships;

namespace Gym.Servicies.Interfaces
{
    public interface IMembershipsService
    {
        Task<IEnumerable<MembershipsViewModel>>GetAllMembershipsAsync(CancellationToken ct=default);
        Task<IEnumerable<PlanSelectViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);

        Task<IEnumerable<MembersSelectViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembershipView, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int memberid, CancellationToken ct = default);

    }
}
