using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace AfyaEats.Models
{
    public class ShoppingListItem
    {
        [Key]
        public int ItemId { get; set; }

        [ForeignKey("ShoppingList")]
        public int ListId { get; set; }

        [ForeignKey("Ingredient")]
        public int IngredientId { get; set; }

        public decimal Quantity { get; set; }

        public bool IsPurchased { get; set; } = false;

        public virtual ShoppingList ShoppingList { get; set; }
        public virtual Ingredient Ingredient { get; set; }
    }
}