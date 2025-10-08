using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace AfyaEats.Models
{
    public class MealIngredient
    {
        [Key]
        public int MealIngredientId { get; set; }

        [ForeignKey("Meal")]
        public int MealId { get; set; }

        [ForeignKey("Ingredient")]
        public int IngredientId { get; set; }

        public decimal Quantity { get; set; }

        public virtual Meal Meal { get; set; }
        public virtual Ingredient Ingredient { get; set; }
    }
}