// FILE: Models/User.cs

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AfyaEats.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50)]
        [Display(Name = "User Name")]
        public string Username { get; set; }

        [Required(ErrorMessage = "First Name is required.")]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required.")]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; }

        // This is the property that will be stored in the database.
        // It should not be bound directly from the form for security reasons.
        public string PasswordHash { get; set; }

        // --- NEW PROPERTIES FOR REGISTRATION FORM ---

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [Display(Name = "Password")]
        [NotMapped] // This tells Entity Framework not to create a column for this property in the database.
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        [NotMapped] // This also will not be mapped to the database.
        public string ConfirmPassword { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<UserRole> UserRoles { get; set; }
    }
}