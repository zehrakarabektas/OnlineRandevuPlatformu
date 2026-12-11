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
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Business> Businesses { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<EmailLog> EmailLogs { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<StaffService> StaffServices { get; set; }
        public DbSet<TimeOff> TimeOffs { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<WorkingHour> WorkingHours { get; set; }
        public DbSet<RefreshToken> RefreshTokens{get;set;}
        public DbSet<Discount> Discounts { get; set; }
   
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<StaffService>()
                .HasKey(s => new { s.StaffId, s.ServiceId });

            modelBuilder.Entity<StaffService>()
                .HasOne(s => s.Staff)
                .WithMany(s => s.StaffServices)
                .HasForeignKey(s => s.StaffId);

            modelBuilder.Entity<StaffService>()
                .HasOne(s => s.Services)
                .WithMany(s => s.StaffServices)
                .HasForeignKey(s => s.ServiceId);

            modelBuilder.Entity<Staff>()
                .HasOne(s => s.User)
                .WithMany(s=>s.Staffs)
                .HasForeignKey(s=> s.UserId)
                .OnDelete(DeleteBehavior.NoAction)
                ;
            
            modelBuilder.Entity<Appointment>()
                .HasOne(a=>a.Customer)
                .WithMany(a=>a.Appointments)
                .HasForeignKey(a=>a.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Appointment>()
                .HasOne(a=>a.Service)
                .WithMany(a=>a.Appointments)
                .HasForeignKey(a=>a.ServiceId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Appointment>()
                .HasOne(a=>a.Staff)
                .WithMany(a=>a.Appointments)
                .HasForeignKey(a=>a.StaffId)
                .OnDelete(DeleteBehavior.NoAction);
            
            modelBuilder.Entity<Business>()
                .HasIndex(b=>b.Slug)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u=>u.Email)
                .IsUnique();

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(r=>r.TokenHash)
                .IsUnique();

            modelBuilder.Entity<Appointment>()
                .HasIndex(a=>a.CancelToken)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .HasIndex(c=>new {c.BusinessId,c.Phone})
                .IsUnique();

            modelBuilder.Entity<Discount>()
                .HasIndex(x => new { x.BusinessId, x.ServiceId }).IsUnique().HasFilter(null);;
            
            modelBuilder.Entity<Discount>()
                .HasOne(x => x.Service).WithMany()
                .HasForeignKey(x => x.ServiceId)
                .OnDelete(DeleteBehavior.NoAction);
           
        }
    }
        
}