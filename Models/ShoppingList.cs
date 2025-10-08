using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace AfyaEats.Models
{
    public class ShoppingList
    {
        [Key]
        public int ListId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [ForeignKey("MealPlan")]
        public int? PlanId { get; set; } // Shopping list can exist without a plan

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual User User { get; set; }
        public virtual MealPlan MealPlan { get; set; }
        public virtual ICollection<ShoppingListItem> ShoppingListItems { get; set; }
    }
}