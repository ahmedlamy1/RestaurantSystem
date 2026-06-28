using RestaurantSystem.Core.DTOs;

namespace RestaurantSystem.Core.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetStatsAsync();
    }
}