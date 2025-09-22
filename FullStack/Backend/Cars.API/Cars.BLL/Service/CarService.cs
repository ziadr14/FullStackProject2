using AutoMapper;
using Cars.BLL.DTOs;
using Cars.BLL.Interface;
using Cars.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cars.BLL.Services
{
    public class CarService : ICarService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CarService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CarDto>> GetAllCarsAsync()
        {
            var cars = await _unitOfWork.Cars.GetAllCarsWithBrandAsync();
            return _mapper.Map<IEnumerable<CarDto>>(cars);
        }

        public async Task<CarDto> GetCarByIdAsync(int id)
        {
            var car = await _unitOfWork.Cars.GetCarByIdWithBrandAsync(id);
            return _mapper.Map<CarDto>(car);
        }
        public async Task<IEnumerable<CarDto>> GetCarsByBrandIdAsync(int brandId)
        {
            var cars = await _unitOfWork.Cars.GetCarsByBrandIdAsync(brandId);
            return _mapper.Map<IEnumerable<CarDto>>(cars);
        }


        public async Task<CarDto> AddCarAsync(CarCreateDto carDto)
        {
            var car = _mapper.Map<Car>(carDto);

            await _unitOfWork.Cars.AddAsync(car);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<CarDto>(car);
        }

        public async Task<CarDto> UpdateCarAsync(CarUpdateDto carDto)
        {
            var car = await _unitOfWork.Cars.GetByIdAsync(carDto.Id);
            if (car is null) return null;

            _mapper.Map(carDto, car);

            await _unitOfWork.CompleteAsync(); 

            return _mapper.Map<CarDto>(car);
        }

        public async Task<bool> DeleteCarAsync(int id)
        {
            var car = await _unitOfWork.Cars.GetByIdAsync(id);
            if (car == null) return false;

            await _unitOfWork.Cars.DeleteAsync(id);
            await _unitOfWork.CompleteAsync();
            return true;
        }

    }
}
