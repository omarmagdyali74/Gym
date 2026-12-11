using Gym.ViewModels.Memberships;
using Gym.ViewModels.Session;

namespace Gym.Servicies.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
        Task<bool>CreateSessionAsync(CreateSessionViewModel createSessionViewModel,CancellationToken ct = default);
        Task<EditSessionViewModel?>GetSessionByIdToEdit(int id,CancellationToken ct = default);
        Task<SessionDetailsViewModel> GetDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id, EditSessionViewModel editSessionViewModel, CancellationToken ct = default);
        Task<SessionViewModel> GetSessionToDeleteAsync(int id, CancellationToken ct = default);
        Task<bool>DeleteSessionAsync(int id, CancellationToken ct = default);
    }
}
