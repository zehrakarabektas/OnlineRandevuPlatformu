using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration=configuration;
        }

        public (string token,int minute,string refreshToken) AccessToken(User user)
        {
            var issuer=_configuration["TokenSettings:Issuer"];
            var audience=_configuration["TokenSettings:Audience"];
            var key=_configuration["TokenSettings:Key"];
            var tokenTime=_configuration.GetValue<int>("TokenSettings:TokenExpireMin");
            var tokenExpireTimeStamp=DateTime.UtcNow.AddMinutes(tokenTime);

            var tokenDescriptor=new SecurityTokenDescriptor
            {
                Subject=new ClaimsIdentity(new[]
                {
                     new Claim(JwtRegisteredClaimNames.Name,user.FullName),
                     new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
                     new Claim(ClaimTypes.Role,((int)user.Role).ToString()),
                     new Claim("businessId",user.BusinessId.ToString()),
                     new Claim("businessName",user.Business.Name),
                     new Claim("slug",user.Business.Slug)
                
                }
                ),
                Expires=tokenExpireTimeStamp,
                Issuer=issuer,
                Audience=audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!)),   
                        SecurityAlgorithms.HmacSha512Signature),
                
            };
            var tokenHandler=new JwtSecurityTokenHandler();
            var securityToken=tokenHandler.CreateToken(tokenDescriptor);
            var accessToken=tokenHandler.WriteToken(securityToken);
            string refreshToken= RefreshToken();

            return (
                token:accessToken,
                minute:(int)tokenExpireTimeStamp.Subtract(DateTime.UtcNow).TotalMinutes,
                refreshToken: refreshToken
            );
        }

    
        public string RefreshToken()
        {
            byte[] number= new byte[32];
            using RandomNumberGenerator random=RandomNumberGenerator.Create();
            random.GetBytes(number);
            return Convert.ToBase64String(number);
        }
    }
}