using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RandevuPlatformuAPI.Data.Configuration
{
    public class BusinessConfiguration:IEntityTypeConfiguration<Businesses>
    {
        public void Configure(EntityTypeBuilder<Businesses> builder)
        {
            builder.Property(b => b.Name).HasMaxLength(150).IsRequired();
            builder.Property(b => b.Slug).HasMaxLength(100).IsRequired();
            builder.Property(b => b.Phone).HasMaxLength(20);
            builder.Property(b => b.Email).HasMaxLength(150);
            builder.Property(b => b.Address).HasMaxLength(300);
            builder.Property(b => b.TimeZone).HasMaxLength(50).IsRequired();

        }
    }
}