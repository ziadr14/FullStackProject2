using Cars.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cars.BLL.Interface
{
    public interface IBrandService
    {
        Task<IEnumerable<BrandDto>> GetAllAsync();
        Task<BrandDto> GetByIdAsync(int id);
        Task<BrandDto> AddAsync(BrandDto brandDto);
        Task<BrandDto> UpdateAsync(BrandDto brandDto);
        Task<bool> DeleteAsync(int id);
    }
}
