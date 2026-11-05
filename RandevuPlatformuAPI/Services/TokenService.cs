using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using RandevuPlatformuAPI.Data;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class TokenService : ITokenService
    {
        private readonly ApiContext _context;
        private readonly IConfiguration _configuration;

        public TokenService(ApiContext context,IConfiguration configuration)
        {
            _context=context;
            _configuration=configuration;
        }

        public (string token,int minute) AccessToken(User user)
        {
            var issuer=_configuration["TokenSettings:Issuer"];
            var audience=_configuration["TokenSettings:Audience"];
            var key=_configuration["TokenSettings:Key"];
            var tokenMin=_configuration.GetValue<int>("TokenSettings:TokenExpireMinute");
            var tokenExpireTimeStamp=DateTime.UtcNow.AddMinutes(tokenMin);

            var tokenDescriptor=new SecurityTokenDescriptor
            {
                Subject=new ClaimsIdentity(new[]
                {
                     new Claim(JwtRegisteredClaimNames.Name,user.FullName),
                     new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
                     new Claim(ClaimTypes.Role,user.Role.ToString()),
                     new Claim("BusinessId",user.BusinessId.ToString())

                }
                ),
                Expires=tokenExpireTimeStamp,
                Issuer=issuer,
                Audience=audience,
                SigningCredentials=new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
                        SecurityAlgorithms.HmacSha512Signature),
                
            };
            var tokenHandler=new JwtSecurityTokenHandler();
            var securityToken=tokenHandler.CreateToken(tokenDescriptor);
            var accessToken=tokenHandler.WriteToken(securityToken);
            return (
                token:accessToken,
                minute:(int)tokenExpireTimeStamp.Subtract(DateTime.UtcNow).TotalSeconds
            );
        }

       

        public string RefresfhToken()
        {
            throw new NotImplementedException();
        }
    }
}