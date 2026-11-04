using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Entities
{
    public class Users
    {
        [Key]
        public int Id { get; set; }

        public int BusinessId { get; set; }
        public Businesses Business { get; set; }=null!;

        [MaxLength(100)]
        public required string FullName { get; set; }

        [EmailAddress][MaxLength(150)]
        public required string Email { get; set; }
        
        [MaxLength(150)]
        public required string PasswordHash { get; set; }
        public byte Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLogInAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public IList<RefreshTokens> RefreshTokens { get; set; }=new List<RefreshTokens>();
        public IList<Staff> Staffs { get; set; }=new List<Staff>();

    }
}