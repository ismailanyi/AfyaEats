using System.ComponentModel.DataAnnotations;

namespace AfyaEats.Models
{
    public class MealCategory
    {
        [Key]   
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category Name is required.")]
        [StringLength(50)]
        public string CategoryName { get; set; }

        public string Description { get; set; }
    }
}