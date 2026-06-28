using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Core.DTOs.MenuItem;
using RestaurantSystem.Core.Interfaces;

namespace RestaurantSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuItemController : ControllerBase
    {
        private readonly IMenuItemService _menuItemService;

        public MenuItemController(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var menuItems = await _menuItemService.GetAllAsync();
            return Ok(menuItems);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var menuItem = await _menuItemService.GetByIdAsync(id);
            if (menuItem == null)
                return NotFound(new { message = "MenuItem not found" });
            return Ok(menuItem);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var menuItems = await _menuItemService.GetByCategoryAsync(categoryId);
            return Ok(menuItems);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create(CreateMenuItemDto createMenuItemDto)
        {
            try
            {
                var result = await _menuItemService.CreateAsync(createMenuItemDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Update(int id, UpdateMenuItemDto updateMenuItemDto)
        {
            try
            {
                var result = await _menuItemService.UpdateAsync(id, updateMenuItemDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _menuItemService.DeleteAsync(id);
                return Ok(new { message = "MenuItem deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/toggle-availability")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ToggleAvailability(int id)
        {
            try
            {
                await _menuItemService.ToggleAvailabilityAsync(id);
                return Ok(new { message = "MenuItem availability updated" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}