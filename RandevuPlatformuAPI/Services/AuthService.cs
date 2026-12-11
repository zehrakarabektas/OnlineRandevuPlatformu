using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto;
using RandevuPlatformuAPI.Dto.BusinessDto;
using RandevuPlatformuAPI.Dto.HomeDto;
using RandevuPlatformuAPI.Dto.Login;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Templates;

namespace RandevuPlatformuAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApiContext _context;
        private readonly IHashService _hasher;
        private readonly IBusinessService _businessService;
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;
        public AuthService(ApiContext context, IHashService hasher, IBusinessService business, IUserService user,ITokenService token)
        {
            _context = context;
            _hasher = hasher;
            _userService = user;
            _businessService = business;
            _tokenService=token;
        }

        //login giris kontrolü 
        //sifreyi hashleyip db ile kontrol
        //ard arda 5 hatalı tıklama kontrolu sonucu 15 dk bekleme suresi
        public async Task<LoginResponseDto> Login(LoginRequestDto login)
        {
            var user = await _context.Users.Include(x=>x.Business).FirstOrDefaultAsync(x => x.Email == login.Email);
            
            if (user != null && user.IsActive)
            {

                if (user.LockoutEnd != null && user.LockoutEnd > DateTime.UtcNow){
                    var minutes = (int)Math.Ceiling((user.LockoutEnd.Value - DateTime.UtcNow).TotalMinutes);
                    throw new InvalidOperationException($"Çok fazla hatalı deneme. {minutes} dakika sonra tekrar deneyin.");
                }
                if (_hasher.PasswordVerify(user, login.Password, user.PasswordHash) == true )
                {
                    var accessToken=_tokenService.AccessToken(user);
                    user.FailedLoginCount=0;
                    user.LastLogInAt=DateTime.UtcNow;
                    user.LockoutEnd=null;
                    _context.RefreshTokens.Add(new RefreshToken
                    {
                        UserId= user.Id,
                        TokenHash= _hasher.TokenHasher(accessToken.refreshToken),
                        ExpiresAt=DateTime.UtcNow.AddHours(2)
                    });
                    await _context.SaveChangesAsync();
                    return new LoginResponseDto
                    {
                        Token=accessToken.token,
                        FullName=user.FullName,
                        TokenTimeMinute=accessToken.minute,
                        RefreshToken=accessToken.refreshToken
                    }; 
                }
                else
                {
                    user.FailedLoginCount+=1;
                    if (user.FailedLoginCount >= 5)
                    {
                        user.LockoutEnd = DateTime.UtcNow.AddMinutes(15);
                        user.FailedLoginCount = 0;
                    }
                    await _context.SaveChangesAsync();
                    throw new UnauthorizedAccessException("E-posta veya şifre hatalı.");
                }
                

            }
            throw new UnauthorizedAccessException("Kullanıcı bulunamadı!");

        }

        public async Task<LoginResponseDto> Register(CreateBusinessDto business)
        {
            if (await _businessService.IsBusinessAsync(business.Url) || await _userService.IsUserAsync(business.user.Email))
            {
                throw new Exception("İşletme veya kullanıcı önceden oluşturulmuş!");
            }
            try
            {
                var newBusiness = new Business()
                {
                    Name = business.Name,
                    Slug = business.Url,
                    Phone= Phone.Normalize(business.Phone),
                    TimeZone = DateTime.UtcNow.ToString(),

                    Users = new List<User>()
                    {
                        new User{
                            FullName=business.user.FullName,
                            Email=business.user.Email,
                            PasswordHash="",
                            Role=UserRole.manager,
                            CreatedAt=DateTime.UtcNow,
                        }

                    }
                };
                await _context.Businesses.AddAsync(newBusiness);

                var user=newBusiness.Users.First();
                var passwordHash = _hasher.PasswordHasher(user, business.user.Password);
                user.PasswordHash = passwordHash;
                await _context.SaveChangesAsync();
                //token doncekki sayfa yonlendirmesi olsun
                var accessToken=_tokenService.AccessToken(user);
                _context.RefreshTokens.Add(new RefreshToken
                {
                    UserId= user.Id,
                    TokenHash= _hasher.TokenHasher(accessToken.refreshToken),
                    ExpiresAt=DateTime.UtcNow.AddHours(2)
                });
                await _context.SaveChangesAsync();
                return new LoginResponseDto
                {
                    Token=accessToken.token,
                    FullName=user.FullName,
                    TokenTimeMinute=accessToken.minute,
                    RefreshToken=accessToken.refreshToken
                };

            }
            catch (Exception)
            {
                throw new Exception("İşletme oluşturulamadı!");
            }
        }

        public async Task<LoginResponseDto> RefreshAuth(RefreshTokenDto refreshToken)
        {
            var hash=_hasher.TokenHasher(refreshToken.Token);
            var response= await _context.RefreshTokens.Include(x=>x.User).ThenInclude(x=>x.Business).Where(x=> x.TokenHash==hash && x.User.IsActive && x.User.Business.IsActive).FirstOrDefaultAsync();

            if(response==null || response.ExpiresAt< DateTime.UtcNow|| response.RevokedAt!=null)
            {
                throw new UnauthorizedAccessException("Oturum kapatıldı.Tekrar giriş yapınız.");
            }

            var accessToken= _tokenService.AccessToken(response.User);
            return new LoginResponseDto
            {
                Token=accessToken.token,
                FullName=response.User.FullName,
                TokenTimeMinute=accessToken.minute,
                RefreshToken=refreshToken.Token
            };
        }

        public async Task LogOut(RefreshTokenDto refreshToken)
        {
            var hash=_hasher.TokenHasher(refreshToken.Token);
            var response= await _context.RefreshTokens.Where(x=> x.TokenHash==hash ).FirstOrDefaultAsync();
            if(response==null || response.ExpiresAt< DateTime.UtcNow)
            {
                return;
            }
            response.RevokedAt= DateTime.UtcNow;
            await _context.SaveChangesAsync();

        }
    }
}