using Cars.BLL.DTOs;
using Cars.BLL.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cars.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CarsController : ControllerBase
    {
        private readonly ICarService _carService;

        public CarsController(ICarService carService)
        {
            _carService = carService;
        }

        [HttpGet]
        public async Task<ActionResult<CarDto>> GetAll()
        {
            var cars = await _carService.GetAllCarsAsync();
            return Ok(cars);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CarDto>> GetById(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null) return NotFound();
            return Ok(car);
        }
        [HttpGet("byBrand/{brandId}")]
        public async Task<ActionResult<IEnumerable<CarDto>>> GetByBrand(int brandId)
        {
            var cars = await _carService.GetCarsByBrandIdAsync(brandId);
            if (cars == null || !cars.Any()) return NotFound("No cars found for this brand.");
            return Ok(cars);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult<CarDto>> Create([FromBody] CarCreateDto carDto)
        {
            var car = await _carService.AddCarAsync(carDto);
            return CreatedAtAction(nameof(GetById), new { id = car.Id }, car);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CarDto>> Update(int id, [FromBody] CarUpdateDto carDto)
        {
            if (id != carDto.Id) return BadRequest();

            var updated = await _carService.UpdateCarAsync(carDto);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]

        public async Task<ActionResult<CarDto>> Delete(int id)
        {
            var deleted = await _carService.DeleteCarAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
