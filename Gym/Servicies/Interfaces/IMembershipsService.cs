using Gym.ViewModels.Memberships;

namespace Gym.Servicies.Interfaces
{
    public interface IMembershipsService
    {
        Task<IEnumerable<MembershipsViewModel>>GetAllMembershipsAsync(CancellationToken ct=default);
    }
}
