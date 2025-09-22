using AutoMapper;
using Cars.BLL.DTOs;
using Cars.BLL.Interface;
using Cars.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cars.BLL.Services
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BrandService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BrandDto>> GetAllAsync()
        {
            var brands = await _unitOfWork.Brands.GetAllAsync();
            return _mapper.Map<IEnumerable<BrandDto>>(brands);
        }

        public async Task<BrandDto> GetByIdAsync(int id)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id);
            return _mapper.Map<BrandDto>(brand);
        }

        public async Task<BrandDto> AddAsync(BrandDto brandDto)
        {
            var brand = _mapper.Map<Brand>(brandDto);
            await _unitOfWork.Brands.AddAsync(brand);
            await _unitOfWork.CompleteAsync();
            return _mapper.Map<BrandDto>(brand);
        }

        public async Task<BrandDto> UpdateAsync(BrandDto brandDto)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(brandDto.Id);
            if (brand == null) return null;

            _mapper.Map(brandDto, brand);
            await _unitOfWork.Brands.UpdateAsync(brand);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<BrandDto>(brand);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id);
            if (brand == null) return false;

            await _unitOfWork.Brands.DeleteAsync(id);
            await _unitOfWork.CompleteAsync();
            return true;
        }
        public async Task<IEnumerable<CarDto>> GetCarsByBrandIdAsync(int brandId)
        {
            var cars = await _unitOfWork.Cars.FindAsync(c => c.BrandId == brandId);
            return _mapper.Map<IEnumerable<CarDto>>(cars);
        }
    }
}
