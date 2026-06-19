using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BUOI6.Models
{
    [Table("DishImages_BIT242338")]
    public class DishImage_BIT242338
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Image URL is required")]
        [StringLength(1000)]
        public string ImageUrl { get; set; } = string.Empty;

        public bool IsThumbnail { get; set; }

        public int DishId { get; set; }

        public Dish_BIT242338? Dish { get; set; }
    }
}
