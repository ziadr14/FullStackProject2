using Cars.DAL.Interface;
using Cars.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetAllOrdersWithCarAsync();
    Task<Order?> GetOrderByIdWithCarAsync(int id);
}
