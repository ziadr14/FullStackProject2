using Cars.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cars.BLL.Interface
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllAsync();
        Task<OrderDto> GetByIdAsync(int id);
        Task<OrderDto> AddAsync(CreateOrderDto orderDto);
        Task<OrderDto> UpdateAsync(OrderDto orderDto);
        Task<bool> DeleteAsync(int id);
    }
}
