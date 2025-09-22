using Cars.DAL.Data;
using Cars.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class CarRepository : Repository<Car>, ICarRepository
{
    private readonly AppDbContext _context;

    public CarRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }
    public async Task<IEnumerable<Car>> GetAllCarsWithBrandAsync()
    {
        return await _context.Cars
            .Include(c => c.Brand)
            .ToListAsync();
    }

    public async Task<Car?> GetCarByIdWithBrandAsync(int id)
    {
        return await _context.Cars
            .Include(c => c.Brand)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
    public async Task<IEnumerable<Car>> GetCarsByBrandIdAsync(int brandId)
    {
        return await _context.Cars
            .Include(c => c.Brand)
            .Where(c => c.BrandId == brandId)
            .ToListAsync();
    }



}
