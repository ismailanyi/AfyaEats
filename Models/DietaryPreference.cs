using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace AfyaEats.Models
{
    public class DietaryPreference
    {
        [Key]
        public int PreferenceId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        public bool IsVegetarian { get; set; } = false;
        public bool IsVegan { get; set; } = false;
        public bool IsGlutenFree { get; set; } = false;
        public bool IsLactoseFree { get; set; } = false;
        public bool IsNutFree { get; set; } = false;
        public bool HasShellfishAllergy { get; set; } = false;
        public string? OtherRestrictions { get; set; }

        public virtual User User { get; set; }
    }
}