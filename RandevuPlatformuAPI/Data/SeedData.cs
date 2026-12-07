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
    public class SeedData
    {

        public static async Task DatabaseAddSeed(ApiContext context, IHashService hashService)
        {
            if (await context.Businesses.AnyAsync()) // diğer kontrolleri eklemem lazım
            {
                Console.WriteLine("Db de veri var");
                return;
            }

            // ---------------- İŞLETMELER ----------------
            var business = new List<Business>(){
                new Business{Name="Elite Güzellik Salonu",Slug="elite-kuafor",Phone="05327882877",Email="elitekuafor@gmail.com",Address="İstanbul/Etiler",TimeZone="Europe/Istanbul",SlotMinutes=30},

                new Business{Name="Maya Clinic",Slug="clinic-maya",Phone="532782977",Email="mayaclinic@gmail.com",Address="London",TimeZone="Europe/London",SlotMinutes=15},
            };
            await context.AddRangeAsync(business);
            Console.WriteLine("business kaydediliyor mu?");
            await context.SaveChangesAsync();

            // ---------------- KULLANICILAR (şifre hepsinde: test.123) ----------------
            var users = new List<User>()
            {
                new User{BusinessId=business[0].Id,FullName="Elit Kayalar",Email="elitkayalar@gmail.com",PasswordHash="",Role=UserRole.manager},
                new User{BusinessId=business[1].Id,FullName="Maya Yılmaz",Email="mayayilmaz@gmail.com",PasswordHash="",Role=UserRole.manager},
                new User{BusinessId=business[1].Id,FullName="Rıfat Çankaya",Email="cankayarifat@gmail.com",PasswordHash="",Role=UserRole.staff},
                new User{BusinessId=business[1].Id,FullName="Fırat Bayrak",Email="bayrakfirat12@gmail.com",PasswordHash="",Role=UserRole.staff},
            };

            foreach (var user in users)
            {
                user.PasswordHash = hashService.PasswordHasher(user, "test.123");
            }
            await context.AddRangeAsync(users);
            await context.SaveChangesAsync();

            // ---------------- ÇALIŞANLAR ----------------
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

            // ---------------- HİZMETLER ----------------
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

            // ---------------- MÜŞTERİLER ----------------
            var customer = new List<Customer>()
            {
                // Elite Güzellik müşterileri
                new Customer{BusinessId=business[0].Id,FullName="Zeynep Yalçın",Phone="02625233421"},
                new Customer{BusinessId=business[0].Id,FullName="Nil Eva",Phone="02625731121"},
                new Customer{BusinessId=business[0].Id,FullName="Selin Yıldız",Phone="05321112233"},
                new Customer{BusinessId=business[0].Id,FullName="Deniz Aydın",Phone="05324445566"},
                new Customer{BusinessId=business[0].Id,FullName="Ece Çelik",Phone="05327778899"},
                new Customer{BusinessId=business[0].Id,FullName="Buse Er",Phone="05331234567"},
                new Customer{BusinessId=business[0].Id,FullName="Pınar Ay",Phone="05332345678"},
                new Customer{BusinessId=business[0].Id,FullName="Melis Can",Phone="05333456789"},
                new Customer{BusinessId=business[0].Id,FullName="İrem Tan",Phone="05334567890"},
                new Customer{BusinessId=business[0].Id,FullName="Ceren Su",Phone="05335678901"},
                new Customer{BusinessId=business[0].Id,FullName="Gül Er",Phone="05336789012"},
                new Customer{BusinessId=business[0].Id,FullName="Sena Uçar",Phone="05337890123"},

                // Maya Clinic müşterileri
                new Customer{BusinessId=business[1].Id,FullName="Ali Veli",Phone="02625739221"},
                new Customer{BusinessId=business[1].Id,FullName="Ali Arslan",Phone="02625739220"},
                new Customer{BusinessId=business[1].Id,FullName="Tuana Arslan",Phone="02625277276"},
                new Customer{BusinessId=business[1].Id,FullName="Kaan Polat",Phone="05329990011"},
                new Customer{BusinessId=business[1].Id,FullName="Onur Ak",Phone="05341112233"},
                new Customer{BusinessId=business[1].Id,FullName="Emre Işık",Phone="05342223344"},
                new Customer{BusinessId=business[1].Id,FullName="Nil Ateş",Phone="05343334455"},
                new Customer{BusinessId=business[1].Id,FullName="Burak Demir",Phone="05344445566"},
            };
            await context.AddRangeAsync(customer);
            Console.WriteLine("customer kaydediliyor mu?");
            await context.SaveChangesAsync();

            // ---------------- RANDEVULAR ----------------
            // Tarihler seed'in çalıştığı güne göre üretilir:
            // bugünden 7 gün öncesinden 7 gün sonrasına kadar.
            // Bugün: her çalışana 2-3 randevu. Diğer günler: her çalışana 0-1 randevu.
            // Saatler 09:00-19:00 arası, aynı çalışanın randevuları çakışmaz.
            // Random sabit tohumla (42) çalışır: her seed'de aynı düzen oluşur.
            var rnd = new Random(42);
            var today = DateTime.Today;
            var now = DateTime.Now;
            var appointment = new List<Appointment>();

            // Saati bir sonraki yarım saate yuvarlar (09:20 -> 09:30)
            DateTime YarimSaateYuvarla(DateTime t)
            {
                var kalan = t.Minute % 30;
                var temiz = new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, 0);
                return kalan == 0 ? temiz : temiz.AddMinutes(30 - kalan);
            }

            // Bitişi geçmişte kalanlar: çoğu tamamlandı, bazıları gelmedi / iptal
            // Gelecektekiler: çoğu onaylandı, bazıları iptal
            appointmentStatus DurumSec(DateTime bitis)
            {
                var r = rnd.Next(100);
                if (bitis <= now)
                    return r < 75 ? appointmentStatus.completed
                         : r < 88 ? appointmentStatus.notComing
                         : appointmentStatus.cancelled;
                return r < 85 ? appointmentStatus.approved : appointmentStatus.cancelled;
            }

            foreach (var isletme in business)
            {
                var bStaff = staff.Where(x => x.BusinessId == isletme.Id).ToList();
                var bServices = service.Where(x => x.BusinessId == isletme.Id).ToList();
                var bCustomers = customer.Where(x => x.BusinessId == isletme.Id).ToList();

                for (int gun = -7; gun <= 7; gun++)
                {
                    var day = today.AddDays(gun);

                    // Pazar kapalı; ama bugün Pazar ise test edebilmek için bugünü atlama
                    if (day.DayOfWeek == System.DayOfWeek.Sunday && gun != 0) continue;

                    var gunSonu = day.AddHours(19);

                    foreach (var st in bStaff)
                    {
                        var current = day.AddHours(9).AddMinutes(30 * rnd.Next(0, 4)); // 09:00 - 10:30 arası başlar
                        var adet = gun == 0 ? rnd.Next(2, 4) : rnd.Next(0, 2); // bugün 2-3, diğer günler 0-1

                        for (int i = 0; i < adet; i++)
                        {
                            var s = bServices[rnd.Next(bServices.Count)];
                            var start = current;
                            var end = start.AddMinutes(s.DurationMinutes);
                            if (end > gunSonu) break;

                            appointment.Add(new Appointment
                            {
                                BusinessId = isletme.Id,
                                StaffId = st.Id,
                                ServiceId = s.Id,
                                CustomerId = bCustomers[rnd.Next(bCustomers.Count)].Id,
                                StartAt = start,
                                Source= (SourceType)rnd.Next(1, 3),
                                EndAt = end,
                                Status = DurumSec(end),
                                Price = s.Price,
                                CancelToken = Guid.NewGuid()
                            });

                            // Sonraki randevu: 0-90 dk boşluk, yarım saate yuvarlanmış
                            current = YarimSaateYuvarla(end.AddMinutes(30 * rnd.Next(0, 4)));
                        }
                    }
                }
            }

            Console.WriteLine($"Seed içinde: {appointment.Count} randevu ekleniyor");
            await context.AddRangeAsync(appointment);
            await context.SaveChangesAsync();
        }



    }

}
