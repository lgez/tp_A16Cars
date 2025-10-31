using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace tp_A16Cars.Models
{
    [Table("Cars")]
    public class Car
    {
            [Key]
            public int Id { get; set; }

            [Required, MaxLength(50)]
            public string Make { get; set; }

            [Required, MaxLength(50)]
            public string Model { get; set; }

            public int Year { get; set; }

            [MaxLength(20)]
            public string Color { get; set; }

            [Column(TypeName = "decimal(18,2)")]
            public decimal Price { get; set; }
        

    
        public Car(int id, string make, string model, int year, string color, decimal price)
        {
            Id = id;
            Make = make;
            Model = model;
            Year = year;
            Color = color;
            Price = price;
        }
        public Car()
        {
           
        }
        public override string ToString()
        {
            return $"{Year} {Make} {Model} - {Color} - ${Price}";
        }




    }
}
