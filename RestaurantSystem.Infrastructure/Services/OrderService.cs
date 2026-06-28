using RestaurantSystem.Core.DTOs.Order;
using RestaurantSystem.Core.Entities;
using RestaurantSystem.Core.Interfaces;

namespace RestaurantSystem.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<OrderDto>> GetAllAsync()
        {
            var orders = await _unitOfWork.Orders.GetAllAsync();
            var users = await _unitOfWork.Users.GetAllAsync();
            var orderItems = await _unitOfWork.OrderItems.GetAllAsync();
            var menuItems = await _unitOfWork.MenuItems.GetAllAsync();

            return orders.Select(o => new OrderDto
            {
                Id = o.Id,
                CustomerId = o.CustomerId,
                CustomerName = users.FirstOrDefault(u => u.Id == o.CustomerId)?.FullName ?? string.Empty,
                Status = o.Status,
                TotalPrice = o.TotalPrice,
                Notes = o.Notes,
                CreatedAt = o.CreatedAt,
                OrderItems = orderItems
                    .Where(oi => oi.OrderId == o.Id)
                    .Select(oi => new OrderItemDto
                    {
                        Id = oi.Id,
                        MenuItemId = oi.MenuItemId,
                        MenuItemName = menuItems.FirstOrDefault(m => m.Id == oi.MenuItemId)?.Name ?? string.Empty,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice,
                        Notes = oi.Notes
                    }).ToList()
            });
        }

        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null) return null;

            var user = await _unitOfWork.Users.GetByIdAsync(order.CustomerId);
            var orderItems = await _unitOfWork.OrderItems.GetAllAsync();
            var menuItems = await _unitOfWork.MenuItems.GetAllAsync();

            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                CustomerName = user?.FullName ?? string.Empty,
                Status = order.Status,
                TotalPrice = order.TotalPrice,
                Notes = order.Notes,
                CreatedAt = order.CreatedAt,
                OrderItems = orderItems
                    .Where(oi => oi.OrderId == order.Id)
                    .Select(oi => new OrderItemDto
                    {
                        Id = oi.Id,
                        MenuItemId = oi.MenuItemId,
                        MenuItemName = menuItems.FirstOrDefault(m => m.Id == oi.MenuItemId)?.Name ?? string.Empty,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice,
                        Notes = oi.Notes
                    }).ToList()
            };
        }

        public async Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int customerId)
        {
            var orders = await _unitOfWork.Orders.GetAllAsync();
            var orderItems = await _unitOfWork.OrderItems.GetAllAsync();
            var menuItems = await _unitOfWork.MenuItems.GetAllAsync();
            var user = await _unitOfWork.Users.GetByIdAsync(customerId);

            return orders
                .Where(o => o.CustomerId == customerId)
                .Select(o => new OrderDto
                {
                    Id = o.Id,
                    CustomerId = o.CustomerId,
                    CustomerName = user?.FullName ?? string.Empty,
                    Status = o.Status,
                    TotalPrice = o.TotalPrice,
                    Notes = o.Notes,
                    CreatedAt = o.CreatedAt,
                    OrderItems = orderItems
                        .Where(oi => oi.OrderId == o.Id)
                        .Select(oi => new OrderItemDto
                        {
                            Id = oi.Id,
                            MenuItemId = oi.MenuItemId,
                            MenuItemName = menuItems.FirstOrDefault(m => m.Id == oi.MenuItemId)?.Name ?? string.Empty,
                            Quantity = oi.Quantity,
                            UnitPrice = oi.UnitPrice,
                            Notes = oi.Notes
                        }).ToList()
                });
        }

        public async Task<OrderDto> CreateAsync(int customerId, CreateOrderDto createOrderDto)
        {
            // التحقق من اليوزر
            var user = await _unitOfWork.Users.GetByIdAsync(customerId);
            if (user == null)
                throw new Exception("User not found");

            // حساب التوتال
            decimal totalPrice = 0;
            var orderItemsList = new List<OrderItem>();

            foreach (var item in createOrderDto.OrderItems)
            {
                var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(item.MenuItemId);
                if (menuItem == null)
                    throw new Exception($"MenuItem {item.MenuItemId} not found");

                if (!menuItem.IsAvailable)
                    throw new Exception($"MenuItem {menuItem.Name} is not available");

                var orderItem = new OrderItem
                {
                    MenuItemId = item.MenuItemId,
                    Quantity = item.Quantity,
                    UnitPrice = menuItem.Price,
                    Notes = item.Notes
                };

                totalPrice += menuItem.Price * item.Quantity;
                orderItemsList.Add(orderItem);
            }

            // عمل الأوردر
            var order = new Order
            {
                CustomerId = customerId,
                Status = OrderStatus.Pending,
                TotalPrice = totalPrice,
                Notes = createOrderDto.Notes
            };

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            // إضافة الـ OrderItems
            foreach (var item in orderItemsList)
            {
                item.OrderId = order.Id;
                await _unitOfWork.OrderItems.AddAsync(item);
            }

            await _unitOfWork.SaveChangesAsync();

            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                CustomerName = user.FullName,
                Status = order.Status,
                TotalPrice = order.TotalPrice,
                Notes = order.Notes,
                CreatedAt = order.CreatedAt,
                OrderItems = orderItemsList.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    MenuItemId = oi.MenuItemId,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    Notes = oi.Notes
                }).ToList()
            };
        }

        public async Task<OrderDto> UpdateStatusAsync(int id, UpdateOrderStatusDto updateOrderStatusDto)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null)
                throw new Exception("Order not found");

            order.Status = updateOrderStatusDto.Status;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return (await GetByIdAsync(id))!;
        }

        public async Task CancelAsync(int id, int customerId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null)
                throw new Exception("Order not found");

            if (order.CustomerId != customerId)
                throw new Exception("Unauthorized");

            if (order.Status != OrderStatus.Pending)
                throw new Exception("Cannot cancel order that is already being processed");

            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}