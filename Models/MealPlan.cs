using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace AfyaEats.Models
{
    public class MealPlan
    {
        [Key]
        public int PlanId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        public DateTime? WeekStartDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual User User { get; set; }
        public virtual ICollection<PlannedMeal> PlannedMeals { get; set; } // Navigation property for PlannedMeals
    }
}