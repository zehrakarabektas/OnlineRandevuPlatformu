using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace RandevuPlatformuAPI.Entities
{
    public class RefreshTokens
    {
        public int Id{get; set;}
        
        public int UserId{get; set;}
        public Users User {get; set;}=null!;

        [MaxLength(200)]
        public required string TokenHash{get; set;}
        public DateTime ExpiresAt{get; set;}
        public DateTime? RevokedAt{get; set;}
        public DateTime CreatedAt{get; set;}

    }
}