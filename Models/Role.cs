using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AfyaEats.Models
{
    public class Role
    {
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Role Name is required.")]
        [StringLength(50)]
        public string RoleName { get; set; }

        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<UserRole> UserRoles { get; set; } // Navigation property for UserRoles
    }
}