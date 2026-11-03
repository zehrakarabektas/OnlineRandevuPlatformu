using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RandevuPlatformuAPI.Entities
{
    public class RefreshTokens
    {
        [Key]
        public int Id{get; set;}
        
        [ForeignKey("Users")]
        public int UserId{get; set;}
        public Users User {get; set;}=null!;
        public required string TokenHash{get; set;}
        public DateTime ExpiresAt{get; set;}
        public DateTime? RevokedAt{get; set;}
        public DateTime CreatedAt{get; set;}

    }
}