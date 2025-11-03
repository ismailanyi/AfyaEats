// File: Models/LoginViewModel.cs
// Purpose: A new model for the login view to ensure proper data binding and validation.

using System.ComponentModel.DataAnnotations;

namespace AfyaEats.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Username is required.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}