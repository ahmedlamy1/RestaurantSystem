using RestaurantSystem.Core.DTOs.MenuItem;
using RestaurantSystem.Core.Entities;
using RestaurantSystem.Core.Interfaces;

namespace RestaurantSystem.Infrastructure.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MenuItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MenuItemDto>> GetAllAsync()
        {
            var menuItems = await _unitOfWork.MenuItems.GetAllAsync();
            var categories = await _unitOfWork.Categories.GetAllAsync();

            return menuItems.Select(m => new MenuItemDto
            {
                Id = m.Id,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price,
                Image = m.Image,
                IsAvailable = m.IsAvailable,
                PreparationTime = m.PreparationTime,
                CategoryId = m.CategoryId,
                CategoryName = categories.FirstOrDefault(c => c.Id == m.CategoryId)?.Name ?? string.Empty
            });
        }

        public async Task<MenuItemDto?> GetByIdAsync(int id)
        {
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(id);
            if (menuItem == null) return null;

            var category = await _unitOfWork.Categories.GetByIdAsync(menuItem.CategoryId);

            return new MenuItemDto
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Description = menuItem.Description,
                Price = menuItem.Price,
                Image = menuItem.Image,
                IsAvailable = menuItem.IsAvailable,
                PreparationTime = menuItem.PreparationTime,
                CategoryId = menuItem.CategoryId,
                CategoryName = category?.Name ?? string.Empty
            };
        }

        public async Task<IEnumerable<MenuItemDto>> GetByCategoryAsync(int categoryId)
        {
            var menuItems = await _unitOfWork.MenuItems.GetAllAsync();
            var category = await _unitOfWork.Categories.GetByIdAsync(categoryId);

            return menuItems
                .Where(m => m.CategoryId == categoryId)
                .Select(m => new MenuItemDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    Price = m.Price,
                    Image = m.Image,
                    IsAvailable = m.IsAvailable,
                    PreparationTime = m.PreparationTime,
                    CategoryId = m.CategoryId,
                    CategoryName = category?.Name ?? string.Empty
                });
        }

        public async Task<MenuItemDto> CreateAsync(CreateMenuItemDto createMenuItemDto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(createMenuItemDto.CategoryId);
            if (category == null)
                throw new Exception("Category not found");

            var menuItem = new MenuItem
            {
                Name = createMenuItemDto.Name,
                Description = createMenuItemDto.Description,
                Price = createMenuItemDto.Price,
                Image = createMenuItemDto.Image,
                PreparationTime = createMenuItemDto.PreparationTime,
                CategoryId = createMenuItemDto.CategoryId,
                IsAvailable = true
            };

            await _unitOfWork.MenuItems.AddAsync(menuItem);
            await _unitOfWork.SaveChangesAsync();

            return new MenuItemDto
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Description = menuItem.Description,
                Price = menuItem.Price,
                Image = menuItem.Image,
                IsAvailable = menuItem.IsAvailable,
                PreparationTime = menuItem.PreparationTime,
                CategoryId = menuItem.CategoryId,
                CategoryName = category.Name
            };
        }

        public async Task<MenuItemDto> UpdateAsync(int id, UpdateMenuItemDto updateMenuItemDto)
        {
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(id);
            if (menuItem == null)
                throw new Exception("MenuItem not found");

            var category = await _unitOfWork.Categories.GetByIdAsync(updateMenuItemDto.CategoryId);
            if (category == null)
                throw new Exception("Category not found");

            menuItem.Name = updateMenuItemDto.Name;
            menuItem.Description = updateMenuItemDto.Description;
            menuItem.Price = updateMenuItemDto.Price;
            menuItem.Image = updateMenuItemDto.Image;
            menuItem.PreparationTime = updateMenuItemDto.PreparationTime;
            menuItem.CategoryId = updateMenuItemDto.CategoryId;
            menuItem.IsAvailable = updateMenuItemDto.IsAvailable;
            menuItem.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.MenuItems.UpdateAsync(menuItem);
            await _unitOfWork.SaveChangesAsync();

            return new MenuItemDto
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Description = menuItem.Description,
                Price = menuItem.Price,
                Image = menuItem.Image,
                IsAvailable = menuItem.IsAvailable,
                PreparationTime = menuItem.PreparationTime,
                CategoryId = menuItem.CategoryId,
                CategoryName = category.Name
            };
        }

        public async Task DeleteAsync(int id)
        {
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(id);
            if (menuItem == null)
                throw new Exception("MenuItem not found");

            await _unitOfWork.MenuItems.DeleteAsync(menuItem);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ToggleAvailabilityAsync(int id)
        {
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(id);
            if (menuItem == null)
                throw new Exception("MenuItem not found");

            menuItem.IsAvailable = !menuItem.IsAvailable;
            menuItem.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.MenuItems.UpdateAsync(menuItem);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}