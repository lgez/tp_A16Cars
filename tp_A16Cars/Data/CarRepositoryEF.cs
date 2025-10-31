using Microsoft.EntityFrameworkCore;
using tp_A16Cars.Models;

namespace tp_A16Cars.Data
{
    public class CarRepositoryEF
    {

        private readonly CarDbContext _context;

        public CarRepositoryEF(CarDbContext context)
        {
            _context = context;
        }

        public async Task<Car> AddCarAsync(Car car)
        {
            _context.Cars.Add(car);
            await _context.SaveChangesAsync();
            return car;
        }

        public async Task<List<Car>> GetAllCarsAsync() => await _context.Cars.ToListAsync();

        public async Task<Car> GetCarByIdAsync(int id) => await _context.Cars.FindAsync(id);

        public async Task UpdateCarAsync(Car car)
        {
            _context.Cars.Update(car);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCarAsync(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Car>> GetCarsByColorAsync(string color)
        {
            return await _context.Cars
                .Where(c => c.Color.ToLower() == color.ToLower())
                .ToListAsync();
        }

        public async Task<List<Car>> GetCarsByPriceLessThanAsync(decimal maxPrice)
        {
            return await _context.Cars
                .Where(c => c.Price < maxPrice)
                .ToListAsync();
        }
    }
}
