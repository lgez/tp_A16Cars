using Microsoft.AspNetCore.Mvc;
using tp_A16Cars.Data;
using tp_A16Cars.Models;

namespace tp_A16Cars.Controllers
{
    [Route("api/ef/car")]
    [ApiController]
    public class CarControllerEF : ControllerBase
    {
        private readonly CarRepositoryEF _repository;

        public CarControllerEF(CarRepositoryEF repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Car>>> GetAllCars() => Ok(await _repository.GetAllCarsAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Car>> GetCarById(int id)
        {
            var car = await _repository.GetCarByIdAsync(id);
            return car == null ? NotFound() : Ok(car);
        }

        [HttpGet("color/{color}")]
        public async Task<ActionResult<IEnumerable<Car>>> GetCarsByColor(string color)
        {
            var cars = await _repository.GetCarsByColorAsync(color);
            return cars.Any() ? Ok(cars) : NotFound();
        }

        [HttpGet("price/{maxPrice:decimal}")]
        public async Task<ActionResult<IEnumerable<Car>>> GetCarsByPriceLessThan(decimal maxPrice)
        {
            var cars = await _repository.GetCarsByPriceLessThanAsync(maxPrice);
            return cars.Any() ? Ok(cars) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult> AddCar([FromBody] Car car)
        {
            var newCar = await _repository.AddCarAsync(car);
            return CreatedAtAction(nameof(GetCarById), new { id = newCar.Id }, newCar);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateCar(int id, [FromBody] Car car)
        {
            if (id != car.Id) return BadRequest("ID mismatch");
            if (await _repository.GetCarByIdAsync(id) == null) return NotFound();

            await _repository.UpdateCarAsync(car);
            return Ok("Car updated successfully");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCar(int id)
        {
            if (await _repository.GetCarByIdAsync(id) == null) return NotFound();

            await _repository.DeleteCarAsync(id);
            return Ok($"Car with ID {id} deleted successfully");
        }
    }
}
