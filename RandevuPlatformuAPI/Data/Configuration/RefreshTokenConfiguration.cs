using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RandevuPlatformuAPI.Data.Configuration
{
    public class RefreshTokenConfiguration:IEntityTypeConfiguration<Entities.RefreshTokens>
    {
        public void Configure(EntityTypeBuilder<Entities.RefreshTokens> builder)
        {
            builder.Property(rt => rt.TokenHash).HasMaxLength(200).IsRequired();
            builder.HasIndex(rt => rt.TokenHash).IsUnique();
        }
        
    }
}