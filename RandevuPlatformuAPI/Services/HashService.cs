using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using RandevuPlatformuAPI.Entities;
using RandevuPlatformuAPI.Services.Interfaces;

namespace RandevuPlatformuAPI.Services
{
    public class HashService : IHashService
    {
        private readonly IPasswordHasher<User> _passwordHasher;

        public HashService(IPasswordHasher<User> passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }

        public string PasswordHasher(User user, string password)
        {
            return _passwordHasher.HashPassword(user,password);
        }

        public bool PasswordVerify(User user, string password, string passwordhash)
        {
            var result= _passwordHasher.VerifyHashedPassword(user,passwordhash,password);
            if (result == PasswordVerificationResult.Failed)
            {
                return false;
            }
            return true;
        }
        public string TokenHasher(string token)
        {
            return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        }
    }
}