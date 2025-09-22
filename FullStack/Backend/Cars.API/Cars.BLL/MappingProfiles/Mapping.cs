using AutoMapper;
using Cars.BLL.DTOs;
using Cars.DAL.Models;

namespace Cars.BLL.MappingProfiles
{
    public class Mapping : Profile
    {
        public Mapping()
        {
            // -------------------------------
            // Car ↔ CarDto
            // -------------------------------
            CreateMap<Car, CarDto>()
                .ForMember(dest => dest.BrandName, opt => opt.MapFrom(src => src.Brand.Name));
            CreateMap<CarDto, Car>();

            // -------------------------------
            // CarCreateDto → Car
            // -------------------------------
            CreateMap<CarCreateDto, Car>();
            CreateMap<Car, CarUpdateDto>().ReverseMap();

            // -------------------------------
            // Brand ↔ BrandDto
            // -------------------------------
            CreateMap<Brand, BrandDto>();
            CreateMap<BrandDto, Brand>();

            // -------------------------------
            // Order ↔ OrderDto
            // -------------------------------
            CreateMap<Order, OrderDto>()
                .ForMember(dest => dest.CarModel, opt => opt.MapFrom(src => src.Car.Model))
                .ForMember(dest => dest.CarPrice, opt => opt.MapFrom(src => src.Car.Price))
                .ForMember(dest => dest.imgUrl, opt => opt.MapFrom(src => src.Car.ImageUrl));

        }
    }
}
