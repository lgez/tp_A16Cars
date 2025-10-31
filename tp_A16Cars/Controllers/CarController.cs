using Microsoft.AspNetCore.Mvc;
using tp_A16Cars.Models;
using tp_A16Cars.Repository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace tp_A16Cars.Controllers
{
    [Route("api/ado/car[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private readonly CarRepository _repository;

        public CarController(CarRepository repository)
        {
            _repository = repository;
        }

        //  GET: api/car
        [HttpGet]
        public ActionResult<IEnumerable<Car>> GetAllCars()
        {
            try
            {
                var cars = _repository.GetAllCars();
                return Ok(cars);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //  GET: api/car/5
        [HttpGet("{id}")]
        public ActionResult<Car> GetCarById(int id)
        {
            try
            {
                var car = _repository.GetCarById(id);
                if (car == null)
                    return NotFound($"Car with ID {id} not found.");
                return Ok(car);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //  GET: api/car/color/Red
        [HttpGet("color/{color}")]
        public ActionResult<IEnumerable<Car>> GetCarsByColor(string color)
        {
            try
            {
                var cars = _repository.GetCarsByColor(color);
                if (cars.Count == 0)
                    return NotFound($"No cars found with color '{color}'.");
                return Ok(cars);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //  GET: api/car/price/25000
        [HttpGet("price/{maxPrice:decimal}")]
        public ActionResult<IEnumerable<Car>> GetCarsByPriceLessThan(decimal maxPrice)
        {
            try
            {
                var cars = _repository.GetCarsByPriceLessThan(maxPrice);
                if (cars.Count == 0)
                    return NotFound($"No cars found with price less than {maxPrice}.");
                return Ok(cars);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //  POST: api/car
        [HttpPost]
        public ActionResult AddCar([FromBody] Car car)
        {
            try
            {
                if (car == null)
                    return BadRequest("Car data is required.");

                int newId = _repository.AddCar(car);
                return CreatedAtAction(nameof(GetCarById), new { id = newId }, car);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //  PUT: api/car/5
        [HttpPut("{id}")]
        public ActionResult UpdateCar(int id, [FromBody] Car car)
        {
            try
            {
                if (car == null || id != car.Id)
                    return BadRequest("Invalid car data or ID mismatch.");

                var existingCar = _repository.GetCarById(id);
                if (existingCar == null)
                    return NotFound($"Car with ID {id} not found.");

                _repository.UpdateCar(car);
                return Ok("Car updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // DELETE: api/car/5
        [HttpDelete("{id}")]
        public ActionResult DeleteCar(int id)
        {
            try
            {
                var existingCar = _repository.GetCarById(id);
                if (existingCar == null)
                    return NotFound($"Car with ID {id} not found.");

                _repository.DeleteCar(id);
                return Ok($"Car with ID {id} deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
