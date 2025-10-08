using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AfyaEats.Models
{
    public class Meal
    {
        [Key]
        public int MealId { get; set; }

        [ForeignKey("User")]
        public int? UserId { get; set; } // Nullable for potential public meals

        [Required(ErrorMessage = "Meal Name is required.")]
        [StringLength(1000)]
        public string MealName { get; set; }

        public string Description { get; set; }

        public string Instructions { get; set; }

        [ForeignKey("MealCategory")]
        public int? CategoryId { get; set; } // Nullable in case category is deleted

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual User User { get; set; }
        public virtual MealCategory MealCategory { get; set; }
    }
}