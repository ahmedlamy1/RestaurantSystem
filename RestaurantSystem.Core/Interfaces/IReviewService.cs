using RestaurantSystem.Core.DTOs.Review;

namespace RestaurantSystem.Core.Interfaces
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>> GetByMenuItemAsync(int menuItemId);
        Task<ReviewDto> CreateAsync(int customerId, CreateReviewDto createReviewDto);
        Task DeleteAsync(int id, int customerId, string role);
    }
}