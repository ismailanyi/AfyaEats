using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace AfyaEats.Models
{
    public class MealHistory
    {
        [Key]
        public int HistoryId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [ForeignKey("Meal")]
        public int MealId { get; set; }

        public DateTime? DatePrepared { get; set; }

        public string Notes { get; set; }

        public virtual User User { get; set; }
        public virtual Meal Meal { get; set; }
    }
}