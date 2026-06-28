using RestaurantSystem.Core.DTOs;
using RestaurantSystem.Core.Entities;
using RestaurantSystem.Core.Interfaces;

namespace RestaurantSystem.Infrastructure.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardDto> GetStatsAsync()
        {
            var orders = await _unitOfWork.Orders.GetAllAsync();
            var users = await _unitOfWork.Users.GetAllAsync();
            var menuItems = await _unitOfWork.MenuItems.GetAllAsync();
            var categories = await _unitOfWork.Categories.GetAllAsync();
            var orderItems = await _unitOfWork.OrderItems.GetAllAsync();
            var payments = await _unitOfWork.Payments.GetAllAsync();

            // Top Menu Items
            var topMenuItems = orderItems
                .GroupBy(oi => oi.MenuItemId)
                .Select(g => new TopMenuItemDto
                {
                    MenuItemId = g.Key,
                    MenuItemName = menuItems.FirstOrDefault(m => m.Id == g.Key)?.Name ?? string.Empty,
                    TotalOrdered = g.Sum(oi => oi.Quantity),
                    TotalRevenue = g.Sum(oi => oi.UnitPrice * oi.Quantity)
                })
                .OrderByDescending(t => t.TotalOrdered)
                .Take(5)
                .ToList();

            // Recent Orders
            var recentOrders = orders
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .Select(o => new RecentOrderDto
                {
                    OrderId = o.Id,
                    CustomerName = users.FirstOrDefault(u => u.Id == o.CustomerId)?.FullName ?? string.Empty,
                    TotalPrice = o.TotalPrice,
                    Status = o.Status.ToString(),
                    CreatedAt = o.CreatedAt
                })
                .ToList();

            return new DashboardDto
            {
                TotalOrders = orders.Count(),
                TotalUsers = users.Count(),
                TotalMenuItems = menuItems.Count(),
                TotalCategories = categories.Count(),
                TotalRevenue = payments.Where(p => p.Status == PaymentStatus.Completed).Sum(p => p.Amount),
                PendingOrders = orders.Count(o => o.Status == OrderStatus.Pending),
                CompletedOrders = orders.Count(o => o.Status == OrderStatus.Delivered),
                CancelledOrders = orders.Count(o => o.Status == OrderStatus.Cancelled),
                TopMenuItems = topMenuItems,
                RecentOrders = recentOrders
            };
        }
    }
}