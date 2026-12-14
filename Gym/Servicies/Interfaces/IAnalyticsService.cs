using Gym.ViewModels.Analytics;

namespace Gym.Servicies.Interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAllAsync(CancellationToken ct = default);
    }
}
