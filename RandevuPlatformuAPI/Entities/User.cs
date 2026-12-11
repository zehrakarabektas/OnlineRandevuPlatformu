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
        
        [MaxLength(500)]
        public required string PasswordHash { get; set; }
        public  UserRole Role{ get; set; }
        public bool IsActive { get; set; }=true;
        public DateTime? LastLogInAt { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.UtcNow;

        public DateTime? LockoutEnd{get;set;}
        public int FailedLoginCount{get;set;}=0;

        public IList<RefreshToken> RefreshTokens { get; set; }=new List<RefreshToken>();
        public IList<Staff> Staffs { get; set; }=new List<Staff>();

    }
}