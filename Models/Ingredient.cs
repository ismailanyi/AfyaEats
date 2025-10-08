using System.ComponentModel.DataAnnotations;

namespace AfyaEats.Models
{
    public class Ingredient
    {
        [Key]
        public int IngredientId { get; set; }

        [Required(ErrorMessage = "Ingredient Name is required.")]
        [StringLength(590)]
        public string IngredientName { get; set; }

        [StringLength(29)]
        public string UnitMeasure { get; set; }

        [StringLength(500)]
        public string Category { get; set; }
    }
}