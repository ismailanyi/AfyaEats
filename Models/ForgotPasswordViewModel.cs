using System.ComponentModel.DataAnnotations;

namespace AfyaEats.Models
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}