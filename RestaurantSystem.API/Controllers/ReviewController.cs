using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Core.DTOs.Review;
using RestaurantSystem.Core.Interfaces;
using System.Security.Claims;

namespace RestaurantSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet("menu-item/{menuItemId}")]
        public async Task<IActionResult> GetByMenuItem(int menuItemId)
        {
            var reviews = await _reviewService.GetByMenuItemAsync(menuItemId);
            return Ok(reviews);
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(CreateReviewDto createReviewDto)
        {
            try
            {
                var customerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var result = await _reviewService.CreateAsync(customerId, createReviewDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var customerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                await _reviewService.DeleteAsync(id, customerId, role);
                return Ok(new { message = "Review deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}