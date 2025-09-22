using AutoMapper;
using Cars.BLL.DTOs;
using Cars.BLL.Interface;
using Cars.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cars.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderDto>> GetAllAsync()
        {
            var orders = await _unitOfWork.Orders.GetAllOrdersWithCarAsync();
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto> GetByIdAsync(int id)
        {
            var order = await _unitOfWork.Orders.GetOrderByIdWithCarAsync(id);
            return _mapper.Map<OrderDto>(order);
        }
        public async Task<OrderDto> AddAsync(CreateOrderDto dto)
        {
            var car = await _unitOfWork.Cars.GetByIdAsync(dto.CarId);
            if (car == null)
                throw new Exception("Car not found");

            var order = new Order
            {
                CarId = dto.CarId,
                BuyerName = dto.BuyerName,
                BuyerPhone = dto.BuyerPhone,
                OrderDate = DateTime.UtcNow
            };

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.CompleteAsync();

            var orderDto = _mapper.Map<OrderDto>(order);
            orderDto.CarModel = car.Model;
            orderDto.CarPrice = car.Price;
            orderDto.imgUrl = car.ImageUrl;

            return orderDto;
        }


        public async Task<OrderDto> UpdateAsync(OrderDto orderDto)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderDto.Id);
            if (order == null) return null;

            _mapper.Map(orderDto, order);
            await _unitOfWork.Orders.UpdateAsync(order);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<OrderDto>(order);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null) return false;

            await _unitOfWork.Orders.DeleteAsync(id);
            await _unitOfWork.CompleteAsync();
            return true;
        }
    }
}
