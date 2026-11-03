using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuPlatformuAPI.Entities
{
    public class Users
    {
        [Key]
        public int Id { get; set; }

        //[ForeignKey("Businesses")]
        public int BusinessId { get; set; }
        public Businesses Business { get; set; }=null!;

        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public byte Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLogInAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<RefreshTokens> RefreshTokens { get; set; }=new List<RefreshTokens>();
        public ICollection<Staff> Staffs { get; set; }=new List<Staff>();

    }
}