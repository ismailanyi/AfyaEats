using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace AfyaEats.Models
{
    public class UserRole
    {
        public int UserRoleId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [ForeignKey("Role")]
        public int RoleId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual User User { get; set; }
        public virtual Role Role { get; set; }
    }
}