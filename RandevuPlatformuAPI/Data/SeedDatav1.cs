using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Data
{
    public class SeedDatav1
    {

        public static async Task DatabaseAddSeed(ApiContext context,IHashService hashService)
        {
            if (await context.Businesses.AnyAsync()) // diğer kontrolleri eklemem lazım
            {
                Console.WriteLine("Db de veri var");
                return;
            }

            var business = new List<Business>(){
                new Business{Name="Elite Güzellik Salonu",Slug="elite-kuafor",Phone="05327882877",Email="elitekuafor@gmail.com",Address="İstanbul/Etiler",TimeZone="Europe/Istanbul",SlotMinutes=30},

                new Business{Name="Maya Clinic",Slug="clinic-maya",Phone="532782977",Email="mayaclinic@gmail.com",Address="London",TimeZone="Europe/London",SlotMinutes=30},
            };
            await context.AddRangeAsync(business);
            Console.WriteLine("business kaydediliyor mu?");
            await context.SaveChangesAsync();

            var users = new List<User>()
            {
                new User{BusinessId=business[0].Id,FullName="Elit Kayalar",Email="elitkayalar@gmail.com",PasswordHash="",Role=UserRole.manager},
                new User{BusinessId=business[1].Id,FullName="Maya Yılmaz",Email="mayayilmaz@gmail.com",PasswordHash="",Role=UserRole.manager},
                new User{BusinessId=business[1].Id,FullName="Rıfat Çankaya",Email="cankayarifat@gmail.com",PasswordHash="",Role=UserRole.staff},
                new User{BusinessId=business[1].Id,FullName="Fırat Bayrak",Email="bayrakfirat12@gmail.com",PasswordHash="",Role=UserRole.staff},
            };

            foreach(var user in users)
            {
                user.PasswordHash=hashService.PasswordHasher(user,"test.123");
            }
            await context.AddRangeAsync(users);
            await context.SaveChangesAsync();

            var staff = new List<Staff>()
            {
                new Staff{BusinessId=business[0].Id,UserId=users[0].Id,FullName="Elit Kayalar",Title="Uzman Kuaför",Color="#50b8de"},
                new Staff{BusinessId=business[1].Id,UserId=users[1].Id,FullName="Maya Yılmaz",Title="Uzman Psikolog",Color="#62e89c"},
                new Staff{BusinessId=business[0].Id,FullName="Melek Kara",Title="Güzellik Uzmanı",Color="#005A9C"},
                new Staff{BusinessId=business[1].Id,UserId=users[2].Id,FullName="Rıfat Çankaya",Title="Psikolog",Color="#A0E0EF"},
                new Staff{BusinessId=business[1].Id,UserId=users[3].Id,FullName="Fırat Bayrak",Title="Psikiyatrist",Color="#03406c"},
                new Staff{BusinessId=business[0].Id,FullName="Ceyda Aslan",Title="Nail Art",Color="#39895c"},

            };
            await context.AddRangeAsync(staff);
            await context.SaveChangesAsync();

            var service = new List<Service>()
            {
                new Service{BusinessId=business[0].Id,Name="Saç Boyama",DurationMinutes=160,Price=3050},
                new Service{BusinessId=business[0].Id,Name="Saç Kesimi",DurationMinutes=20,Price=1000},
                new Service{BusinessId=business[0].Id,Name="Saç Fönü",DurationMinutes=60,Price=800},
                new Service{BusinessId=business[0].Id,Name="Nail Art",DurationMinutes=30,Price=2000},
                new Service{BusinessId=business[0].Id,Name="Bakım",DurationMinutes=45,Price=2500},

                new Service{BusinessId=business[1].Id,Name="Aile Danışmanlığı",DurationMinutes=35,Price=4000},
                new Service{BusinessId=business[1].Id,Name="Çift Terapisti",DurationMinutes=100,Price=5000},
                new Service{BusinessId=business[1].Id,Name="Çocuk Terapisti",DurationMinutes=30,Price=3000},
                new Service{BusinessId=business[1].Id,Name="Oyun Terapisi",DurationMinutes=40,Price=2300},
                new Service{BusinessId=business[1].Id,Name="Terapist",DurationMinutes=50,Price=1000}
            };
            await context.AddRangeAsync(service);
            Console.WriteLine("service kaydediliyor mu?");
            await context.SaveChangesAsync();

            var customer = new List<Customer>()
            {
                new Customer{BusinessId=business[1].Id,FullName="Ali Veli",Phone="02625739221"},
                new Customer{BusinessId=business[0].Id,FullName="Zeynep Yalçın",Phone="02625233421"},
                new Customer{BusinessId=business[0].Id,FullName="Nil Eva",Phone="02625731121"},
                new Customer{BusinessId=business[1].Id,FullName="Ali Arslan",Phone="02625739220"},
                new Customer{BusinessId=business[1].Id,FullName="Tuana Arslan",Phone="02625277276"}
            };
            await context.AddRangeAsync(customer);
            Console.WriteLine("service kaydediliyor mu?");
            await context.SaveChangesAsync();

            var appointment = new List<Appointment>()               //CUSTOMER ID EKLENMEK ZORUNDAYIM
            {
                new Appointment { BusinessId=business[0].Id, StaffId=staff[0].Id, ServiceId=service[0].Id,CustomerId = customer[1].Id,StartAt = new DateTime(2026, 12, 1, 10, 0, 0), EndAt = new DateTime(2026, 12, 1, 12, 40, 0), Status = appointmentStatus.approved, Price = 3050,CancelToken = Guid.NewGuid() },
                new Appointment { BusinessId=business[0].Id, StaffId=staff[2].Id, ServiceId=service[3].Id,CustomerId = customer[2].Id,StartAt = new DateTime(2026, 12, 1, 13, 0, 0), EndAt = new DateTime(2026, 12, 1, 13, 30, 0), Status = appointmentStatus.completed, Price = 2000,CancelToken = Guid.NewGuid() },
                new Appointment { BusinessId=business[0].Id, StaffId=staff[5].Id, ServiceId=service[3].Id,CustomerId = customer[1].Id,StartAt = new DateTime(2026, 11, 1, 14, 0, 0), EndAt = new DateTime(2026, 11, 1, 14, 30, 0), Status = appointmentStatus.notComing, Price = 2000,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[0].Id, StaffId=staff[0].Id, ServiceId=service[1].Id, CustomerId = customer[2].Id,StartAt = new DateTime(2026, 12, 2, 9, 30, 0), EndAt = new DateTime(2026, 12, 2, 9, 50, 0), Status = appointmentStatus.cancelled, Price = 1000,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[0].Id, StaffId=staff[2].Id, ServiceId=service[4].Id, CustomerId = customer[1].Id,StartAt = new DateTime(2026, 12, 2, 11, 0, 0), EndAt = new DateTime(2026, 12, 2, 11, 45, 0), Status = appointmentStatus.completed, Price = 2500 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[0].Id, StaffId=staff[5].Id, ServiceId=service[3].Id, CustomerId = customer[2].Id,StartAt = new DateTime(2026, 12, 2, 15, 0, 0), EndAt = new DateTime(2026, 12, 2, 15, 30, 0), Status = appointmentStatus.approved, Price = 2000 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[0].Id, StaffId=staff[0].Id, ServiceId=service[2].Id, CustomerId = customer[1].Id,StartAt = new DateTime(2026, 11, 3, 10, 0, 0), EndAt = new DateTime(2026, 11, 3, 11, 0, 0), Status = appointmentStatus.approved, Price = 800 ,CancelToken = Guid.NewGuid()},                    
                new Appointment { BusinessId=business[0].Id, StaffId=staff[2].Id, ServiceId=service[4].Id, CustomerId = customer[2].Id, StartAt = new DateTime(2026, 12, 3, 12, 0, 0), EndAt = new DateTime(2026, 12, 3, 12, 45, 0), Status = appointmentStatus.notComing, Price = 2500 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[0].Id, StaffId=staff[5].Id, ServiceId=service[3].Id, CustomerId = customer[2].Id,StartAt = new DateTime(2026, 12, 3, 14, 0, 0), EndAt = new DateTime(2026, 12, 3, 14, 30, 0), Status = appointmentStatus.completed, Price = 2000 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[0].Id, StaffId=staff[0].Id, ServiceId=service[1].Id, CustomerId = customer[1].Id,StartAt = new DateTime(2026, 12, 4, 16, 0, 0), EndAt = new DateTime(2026, 12, 4, 16, 20, 0), Status = appointmentStatus.completed, Price = 1000 ,CancelToken = Guid.NewGuid()},

                new Appointment { BusinessId=business[1].Id, StaffId=staff[1].Id, ServiceId=service[5].Id,CustomerId = customer[0].Id, StartAt = new DateTime(2026, 12, 1, 10, 0, 0), EndAt = new DateTime(2026, 12, 1, 10, 35, 0), Status = appointmentStatus.approved, Price = 4000 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[1].Id, StaffId=staff[3].Id, ServiceId=service[7].Id, CustomerId = customer[3].Id,StartAt = new DateTime(2026, 12, 1, 11, 0, 0), EndAt = new DateTime(2026, 12, 1, 11, 30, 0), Status = appointmentStatus.approved, Price = 3000 ,CancelToken = Guid.NewGuid()},                    
                new Appointment { BusinessId=business[1].Id, StaffId=staff[4].Id, ServiceId=service[9].Id, CustomerId = customer[4].Id, StartAt = new DateTime(2026, 12, 1, 14, 0, 0), EndAt = new DateTime(2026, 12, 1, 14, 50, 0), Status = appointmentStatus.approved, Price = 1000 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[1].Id, StaffId=staff[1].Id, ServiceId=service[6].Id, CustomerId = customer[0].Id,StartAt = new DateTime(2026, 12, 2, 10, 0, 0), EndAt = new DateTime(2026, 12, 2, 11, 40, 0), Status = appointmentStatus.approved, Price = 5000 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[1].Id, StaffId=staff[3].Id, ServiceId=service[8].Id, CustomerId = customer[3].Id,StartAt = new DateTime(2026, 12, 2, 13, 0, 0), EndAt = new DateTime(2026, 12, 2, 13, 40, 0), Status = appointmentStatus.cancelled, Price = 2300 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[1].Id, StaffId=staff[4].Id, ServiceId=service[9].Id, CustomerId = customer[4].Id,StartAt = new DateTime(2026, 12, 2, 15, 0, 0), EndAt = new DateTime(2026, 12, 2, 15, 50, 0), Status = appointmentStatus.completed, Price = 1000 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[1].Id, StaffId=staff[1].Id, ServiceId=service[5].Id, CustomerId = customer[0].Id,StartAt = new DateTime(2026, 12, 3, 9, 30, 0), EndAt = new DateTime(2026, 12, 3, 10, 5, 0), Status = appointmentStatus.notComing, Price = 4000 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[1].Id, StaffId=staff[3].Id, ServiceId=service[7].Id, CustomerId = customer[3].Id,StartAt = new DateTime(2026, 12, 3, 11, 0, 0), EndAt = new DateTime(2026, 12, 3, 11, 30, 0), Status = appointmentStatus.completed, Price = 3000 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[1].Id, StaffId=staff[4].Id, ServiceId=service[9].Id, CustomerId = customer[4].Id,StartAt = new DateTime(2026, 12, 4, 10, 0, 0), EndAt = new DateTime(2026, 12, 4, 10, 50, 0), Status = appointmentStatus.cancelled, Price = 1000 ,CancelToken = Guid.NewGuid()},
                new Appointment { BusinessId=business[1].Id, StaffId=staff[1].Id, ServiceId=service[6].Id, CustomerId = customer[0].Id,StartAt = new DateTime(2026, 12, 4, 14, 0, 0), EndAt = new DateTime(2026, 12, 4, 15, 40, 0), Status = appointmentStatus.approved, Price = 5000 ,CancelToken = Guid.NewGuid()}
            };
            Console.WriteLine("Seed içinde");
            await context.AddRangeAsync(appointment);
            await context.SaveChangesAsync();
        }



    }

}