using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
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
        public async Task<GetProfileDto> GetProfile(int userId)
        {
            var user = await _context.Users.Include(x => x.Business).FirstOrDefaultAsync(x => x.Id == userId)
                ?? throw new KeyNotFoundException("Kullanıcı bulunamadı!");

            var title = await _context.Staff.Where(s => s.UserId == userId).Select(s => s.Title).FirstOrDefaultAsync();
        
            return new GetProfileDto
            {
                FullName = user.FullName,
                Email = user.Email,
                BusinessName = user.Business.Name,
                Title = title
            };

        }

        public async Task UpdateProfileAsync(int userId, UpdateProfileDto updateProfileDto)
        {
            var user= await _context.Users.FirstOrDefaultAsync(x=>x.Id==userId);
            if (user == null)
                throw new KeyNotFoundException("Güncellenecek kullanıcı bulunamadı!");

            var emailChanged = !string.Equals(user.Email, updateProfileDto.Email, StringComparison.OrdinalIgnoreCase);
            if (emailChanged)
            {
                if (string.IsNullOrWhiteSpace(updateProfileDto.CurrentPassword) || !_hasher.PasswordVerify(user, updateProfileDto.CurrentPassword, user.PasswordHash))
                    throw new InvalidOperationException("Şifre hatalı!");
        
                if (await _context.Users.AnyAsync(x => x.Email == updateProfileDto.Email && x.Id != userId))
                    throw new InvalidOperationException("Bu e-posta adresi kullanılmakta!");
        
                user.Email = updateProfileDto.Email ?? user.Email;
            }
        
            user.FullName = updateProfileDto.FullName?? user.FullName;
            var staff = await _context.Staff.FirstOrDefaultAsync(s => s.UserId == userId);
            if (staff != null)
            {
                staff.FullName = user.FullName;
                staff.Email = user.Email;
            }
            await _context.SaveChangesAsync();
        }

        public async Task ChangePasswordAsync(int userId, UpdatePasswordDto updatePasswordDto)
        {
            var user= await _context.Users.FirstOrDefaultAsync(x=>x.Id==userId)?? throw new KeyNotFoundException("Güncellenecek kullanıcı bulunamadı!");
            if (string.IsNullOrWhiteSpace(updatePasswordDto.CurrentPassword) || !_hasher.PasswordVerify(user, updatePasswordDto.CurrentPassword, user.PasswordHash))
                    throw new InvalidOperationException("Şifre hatalı!");
            if (_hasher.PasswordVerify(user, updatePasswordDto.NewPassword, user.PasswordHash))
                    throw new InvalidOperationException("Yeni şifre eskisiyle aynı olamaz.");
            user.PasswordHash= _hasher.PasswordHasher(user,updatePasswordDto.NewPassword);
            var refreshTokens= await _context.RefreshTokens.Where(x=>x.RevokedAt==null&& x.UserId==user.Id).ToListAsync();
            foreach (var token in refreshTokens)
                token.RevokedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        
        }
    }
}