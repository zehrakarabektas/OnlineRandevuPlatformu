using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Data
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
        //public DbSet<StaffServices> StaffServices { get; set; }
        public DbSet<TimeOffs> TimeOffs { get; set; }
        public DbSet<WorkingHours> Users { get; set; }
        public DbSet<WorkingHours> WorkingHours { get; set; }
   
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StaffServices>()
                .HasKey(ss => new { ss.StaffId, ss.ServiceId });

            modelBuilder.Entity<StaffServices>()
                .HasOne(ss => ss.Staff)
                .WithMany(s => s.StaffServices)
                .HasForeignKey(ss => ss.StaffId);

            modelBuilder.Entity<StaffServices>()
                .HasOne(ss => ss.Services)
                .WithMany(s => s.StaffServices)
                .HasForeignKey(ss => ss.ServiceId);

            modelBuilder.Entity<Staff>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s=> s.UserId)
                .OnDelete(DeleteBehavior.NoAction)
                ;
            
            modelBuilder.Entity<Appointments>()
                .HasOne(a=>a.Customer)
                .WithMany()
                .HasForeignKey(a=>a.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Appointments>()
                .HasOne(a=>a.Service)
                .WithMany()
                .HasForeignKey(a=>a.ServiceId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Appointments>()
                .HasOne(a=>a.Staff)
                .WithMany()
                .HasForeignKey(a=>a.StaffId)
                .OnDelete(DeleteBehavior.NoAction);
            
        }
    }
        
}