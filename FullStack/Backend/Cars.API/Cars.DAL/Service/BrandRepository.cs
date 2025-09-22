using Cars.DAL.Data;
using Cars.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class BrandRepository : Repository<Brand>, IBrandRepository
{
    private readonly AppDbContext _context;

    public BrandRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }


}
