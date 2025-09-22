using Cars.DAL.Data;
using Cars.DAL.Models;
using Cars.DAL.Service;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> GetAllOrdersWithCarAsync()
    {
        return await _context.Orders
            .Include(o => o.Car)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderByIdWithCarAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.Car)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

}
