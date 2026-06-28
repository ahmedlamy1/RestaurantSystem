using RestaurantSystem.Core.DTOs.Review;
using RestaurantSystem.Core.Entities;
using RestaurantSystem.Core.Interfaces;

namespace RestaurantSystem.Infrastructure.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ReviewDto>> GetByMenuItemAsync(int menuItemId)
        {
            var reviews = await _unitOfWork.Reviews.GetAllAsync();
            var users = await _unitOfWork.Users.GetAllAsync();
            var menuItems = await _unitOfWork.MenuItems.GetAllAsync();

            return reviews
                .Where(r => r.MenuItemId == menuItemId)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    CustomerId = r.CustomerId,
                    CustomerName = users.FirstOrDefault(u => u.Id == r.CustomerId)?.FullName ?? string.Empty,
                    MenuItemId = r.MenuItemId,
                    MenuItemName = menuItems.FirstOrDefault(m => m.Id == r.MenuItemId)?.Name ?? string.Empty,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                });
        }

        public async Task<ReviewDto> CreateAsync(int customerId, CreateReviewDto createReviewDto)
        {
            // التحقق من اليوزر
            var user = await _unitOfWork.Users.GetByIdAsync(customerId);
            if (user == null)
                throw new Exception("User not found");

            // التحقق من الـ MenuItem
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(createReviewDto.MenuItemId);
            if (menuItem == null)
                throw new Exception("MenuItem not found");

            // التحقق من الـ Rating
            if (createReviewDto.Rating < 1 || createReviewDto.Rating > 5)
                throw new Exception("Rating must be between 1 and 5");

            var review = new Review
            {
                CustomerId = customerId,
                MenuItemId = createReviewDto.MenuItemId,
                Rating = createReviewDto.Rating,
                Comment = createReviewDto.Comment
            };

            await _unitOfWork.Reviews.AddAsync(review);
            await _unitOfWork.SaveChangesAsync();

            return new ReviewDto
            {
                Id = review.Id,
                CustomerId = review.CustomerId,
                CustomerName = user.FullName,
                MenuItemId = review.MenuItemId,
                MenuItemName = menuItem.Name,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }

        public async Task DeleteAsync(int id, int customerId, string role)
        {
            var review = await _unitOfWork.Reviews.GetByIdAsync(id);
            if (review == null)
                throw new Exception("Review not found");

            // Admin يقدر يمسح أي Review، Customer يمسح بتاعته بس
            if (role != "Admin" && review.CustomerId != customerId)
                throw new Exception("Unauthorized");

            await _unitOfWork.Reviews.DeleteAsync(review);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}