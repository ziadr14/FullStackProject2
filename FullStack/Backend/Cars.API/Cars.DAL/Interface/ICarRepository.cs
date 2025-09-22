using Cars.DAL.Interface;
using Cars.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICarRepository : IRepository<Car>
{
    Task<IEnumerable<Car>> GetAllCarsWithBrandAsync();
    Task<Car?> GetCarByIdWithBrandAsync(int id);
    Task<IEnumerable<Car>> GetCarsByBrandIdAsync(int brandId);


}
