using ECommerce.Core.Entities;

namespace ECommerce.Core.Interfaces;

public interface IOrderRepository  // Asegurar que sea public
{
    Task<Order?> GetByIdAsync(int id);
    Task<IEnumerable<Order>> GetByUserIdAsync(int userId);
    Task<Order> AddAsync(Order order);
    Task UpdateAsync(Order order);
    Task UpdateStatusAsync(int orderId, string status);
}