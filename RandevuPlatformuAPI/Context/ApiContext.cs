using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.context
{
    public class ApiContext:DbContext
    {
        public ApiContext(DbContextOptions<ApiContext> options):base(options)
        {
            
        }
        public DbSet<Appointments> Appointments { get; set; }
        public DbSet<Businesses> Businesses { get; set; }
        public DbSet<Customers> Customers { get; set; }
        public DbSet<EmailLogs> EmailLogs { get; set; }
        public DbSet<Services> Services { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<StaffServices> StaffServices { get; set; }
        public DbSet<TimeOffs> TimeOffs { get; set; }
        public DbSet<WorkingHours> Users { get; set; }
        public DbSet<WorkingHours> WorkingHours { get; set; }
        
    }
}