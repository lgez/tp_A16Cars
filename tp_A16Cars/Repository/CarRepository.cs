using Microsoft.Data.SqlClient;
using System.Data;
using tp_A16Cars.Models;

namespace tp_A16Cars.Repository
{
    public class CarRepository {

        private readonly string _connectionString;

        public CarRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("defaultConnection");
        }

        // ➕ CREATE
        public int AddCar(Car car)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_AddCar", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Make", car.Make);
            cmd.Parameters.AddWithValue("@Model", car.Model);
            cmd.Parameters.AddWithValue("@Year", car.Year);
            cmd.Parameters.AddWithValue("@Color", car.Color);
            cmd.Parameters.AddWithValue("@Price", car.Price);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        // 📖 READ ALL
        public List<Car> GetAllCars()
        {
            List<Car> cars = new();
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetAllCars", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                cars.Add(new Car
                {
                    Id = (int)reader["Id"],
                    Make = reader["Make"].ToString(),
                    Model = reader["Model"].ToString(),
                    Year = (int)reader["Year"],
                    Color = reader["Color"].ToString(),
                    Price = (decimal)reader["Price"]
                });
            }
            return cars;
        }

        // 🔍 READ BY ID
        public Car GetCarById(int id)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetCarById", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Car
                {
                    Id = (int)reader["Id"],
                    Make = reader["Make"].ToString(),
                    Model = reader["Model"].ToString(),
                    Year = (int)reader["Year"],
                    Color = reader["Color"].ToString(),
                    Price = (decimal)reader["Price"]
                };
            }
            return null;
        }

        // ✏️ UPDATE
        public void UpdateCar(Car car)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_UpdateCar", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", car.Id);
            cmd.Parameters.AddWithValue("@Make", car.Make);
            cmd.Parameters.AddWithValue("@Model", car.Model);
            cmd.Parameters.AddWithValue("@Year", car.Year);
            cmd.Parameters.AddWithValue("@Color", car.Color);
            cmd.Parameters.AddWithValue("@Price", car.Price);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // ❌ DELETE
        public void DeleteCar(int id)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_DeleteCar", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        // 🎨 GET BY COLOR
        public List<Car> GetCarsByColor(string color)
        {
            List<Car> cars = new();
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetCarsByColor", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Color", color);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                cars.Add(new Car
                {
                    Id = (int)reader["Id"],
                    Make = reader["Make"].ToString(),
                    Model = reader["Model"].ToString(),
                    Year = (int)reader["Year"],
                    Color = reader["Color"].ToString(),
                    Price = (decimal)reader["Price"]
                });
            }
            return cars;
        }

        // 💲 GET BY PRICE LESS THAN
        public List<Car> GetCarsByPriceLessThan(decimal maxPrice)
        {
            List<Car> cars = new();
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand("sp_GetCarsByPriceLessThan", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MaxPrice", maxPrice);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                cars.Add(new Car
                {
                    Id = (int)reader["Id"],
                    Make = reader["Make"].ToString(),
                    Model = reader["Model"].ToString(),
                    Year = (int)reader["Year"],
                    Color = reader["Color"].ToString(),
                    Price = (decimal)reader["Price"]
                });
            }
            return cars;
        }


    }
}
