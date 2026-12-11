using RandevuPlatformuAPI.Entities;

namespace RandevuPlatformuAPI.Services.Interfaces
{
    public interface IHashService
    {
        string PasswordHasher(User user,string password);
        bool PasswordVerify(User user,string password,string passwordhash);
        string TokenHasher(string token);
    }
}