using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        public int BusinessId { get; set; }
        public Business Business { get; set; }=null!;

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

        public IList<RefreshToken> RefreshTokens { get; set; }=new List<RefreshToken>();
        public IList<Staff> Staffs { get; set; }=new List<Staff>();

    }
}