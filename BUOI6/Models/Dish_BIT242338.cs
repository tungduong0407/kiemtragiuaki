using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BUOI6.Models
{
    [Table("Dishes_BIT242338")]
    public class Dish_BIT242338
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 100000000, ErrorMessage = "Price must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Preparation time must be greater than 0")]
        public int PreparationTime { get; set; }

        public bool IsAvailable { get; set; } = true;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Dish category is required")]
        public int DishCategoryId { get; set; }

        public DishCategory_BIT242338? DishCategory { get; set; }

        public List<DishImage_BIT242338> DishImages { get; set; } = new();
    }
}
