using Cars.BLL.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cars.BLL.Interface
{
    public interface ICarService
    {
        Task<IEnumerable<CarDto>> GetAllCarsAsync();
        Task<CarDto> GetCarByIdAsync(int id);
        Task<IEnumerable<CarDto>> GetCarsByBrandIdAsync(int brandId);

        Task<CarDto> AddCarAsync(CarCreateDto carDto);
        Task<CarDto> UpdateCarAsync(CarUpdateDto carDto);
        Task<bool> DeleteCarAsync(int id);
    }
}
