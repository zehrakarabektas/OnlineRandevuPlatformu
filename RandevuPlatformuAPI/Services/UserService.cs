using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using PasswordGenerator;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.Users;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Templates;

namespace RandevuPlatformuAPI.Services
{
    public class UserService : IUserService
    {
        private readonly ApiContext _context;
        private readonly IHashService _hasher;
        private readonly IMailService _mailService;

        public UserService(ApiContext context, IHashService hasher, IMailService mailService)
        {
            _context = context;
            _hasher = hasher;
            _mailService = mailService;
        }

        public async Task<bool> IsUserAsync(string eposta)
        {
            var result = await _context.Users.AnyAsync(x => x.Email == eposta);
            return result;
        }
        public async Task<int> CreateUser(int businessId,CreateUsersDto createUser)
        {
            try
            {
                if (await IsUserAsync(createUser.Email))
                {
                    throw new Exception("Bu eposta adresi kullanılmakta!");
                }
                var password = new Password(8).IncludeUppercase().IncludeNumeric().Next();  //rastgele password olusturma işlemi tanımlanacak

                var user = new User
                {
                    FullName = createUser.FullName,
                    BusinessId = businessId,   // buraya bakılcak sonra hata veriyor
                    Email = createUser.Email,
                    PasswordHash = "",
                    Role = createUser.Role,
                    CreatedAt = DateTime.UtcNow,
                };

                var passwordHash = _hasher.PasswordHasher(user, password);
                user.PasswordHash = passwordHash;
                //mail atılcak gecici sifre mail acıp sahte password alcam 
                var businessName = await _context.Businesses.Where(b => b.Id == user.BusinessId).Select(b => b.Name).FirstOrDefaultAsync();
                var (subject, body) = MailTemplates.UserCreated(password, businessName ?? "");
                await _mailService.SendMailAsync(user.Email, subject, body);
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
                return user.Id;

            }
            catch (Exception)
            {
                throw new Exception("Kullanıcı oluşturulamadı!");
            }
        }
    }
}