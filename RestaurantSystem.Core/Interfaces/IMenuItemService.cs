using RestaurantSystem.Core.DTOs.MenuItem;

namespace RestaurantSystem.Core.Interfaces
{
    public interface IMenuItemService
    {
        Task<IEnumerable<MenuItemDto>> GetAllAsync();
        Task<MenuItemDto?> GetByIdAsync(int id);
        Task<IEnumerable<MenuItemDto>> GetByCategoryAsync(int categoryId);
        Task<MenuItemDto> CreateAsync(CreateMenuItemDto createMenuItemDto);
        Task<MenuItemDto> UpdateAsync(int id, UpdateMenuItemDto updateMenuItemDto);
        Task DeleteAsync(int id);
        Task ToggleAvailabilityAsync(int id);
    }
}