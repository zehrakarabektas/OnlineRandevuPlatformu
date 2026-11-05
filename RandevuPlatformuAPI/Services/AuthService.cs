using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Dto.BusinessDto;
using RandevuPlatformuAPI.Dto.HomeDto;
using RandevuPlatformuAPI.Dto.Login;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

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
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == login.ePosta);

            if (user != null)
            {
                // hashleme metodu eklencek
                //var passwordHash=login.Password;
                if (_hasher.PasswordVerify(user, login.Password, user.PasswordHash) == true && user.IsActive)
                {
                    //token alıncak ve donulcek
                    //return new LoginRequestDto
                    var accessToken=_tokenService.AccessToken(user);
                    
                    return new LoginResponseDto
                    {
                        Token=accessToken.token,
                        FullName=user.FullName,
                        TokenTimeMinute=accessToken.minute
                    };
                    //basarılı giriste tarih guncellemesi olcak
                }

            }
            throw new Exception("Eposta veya şifre hatalı...");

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
                    TimeZone = DateTime.UtcNow.ToString(),

                    Users = new List<User>()
                    {
                        new User{
                            FullName=business.user.FullName,
                            Email=business.user.Email,
                            PasswordHash="",
                            Role=UserRole.manager,
                            CreatedAt=DateTime.UtcNow,
                            //RefreshTokens=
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
                return new LoginResponseDto
                {
                    Token=accessToken.token,
                    FullName=user.FullName,
                    TokenTimeMinute=accessToken.minute
                };


            }
            catch (System.Exception)
            {
                throw new Exception("İşletme oluşturulamadı!");
            }
        }
    }
}