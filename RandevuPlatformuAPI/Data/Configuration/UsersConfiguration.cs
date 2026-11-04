using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RandevuPlatformuAPI.Data.Configuration
{
    public class UsersConfiguration:IEntityTypeConfiguration<Entities.Users>
    {
        public void Configure(EntityTypeBuilder<Entities.Users> builder)
        {
            builder.Property(u => u.FullName).HasMaxLength(100).IsRequired();
            builder.Property(u => u.Email).HasMaxLength(150);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.PasswordHash).HasMaxLength(500).IsRequired();
            builder.Property(u => u.Role).IsRequired();
            builder.Property(u => u.IsActive).IsRequired();
        }
        
    }
}