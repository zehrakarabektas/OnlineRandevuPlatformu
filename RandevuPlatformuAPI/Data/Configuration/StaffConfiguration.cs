using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RandevuPlatformuAPI.Data.Configuration
{
    public class StaffConfiguration:IEntityTypeConfiguration<Entities.Staff>
    {
        public void Configure(EntityTypeBuilder<Entities.Staff> builder)
        {
            builder.Property(s => s.FullName).HasMaxLength(100);
            builder.Property(s => s.Phone).HasMaxLength(20);
            builder.Property(s => s.Email).HasMaxLength(150);
            
        }
        
    }
}