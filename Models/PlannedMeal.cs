using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AfyaEats.Models
{
    public class PlannedMeal
    {
        public int PlannedMealId { get; set; }

        [ForeignKey("MealPlan")]
        public int PlanId { get; set; }

        [ForeignKey("Meal")]
        public int MealId { get; set; }

        [Required]
        [StringLength(10)]
        public string DayOfWeek { get; set; }

        [Required]
        [StringLength(20)]
        public string MealType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual MealPlan MealPlan { get; set; }
        public virtual Meal Meal { get; set; }
    }
}