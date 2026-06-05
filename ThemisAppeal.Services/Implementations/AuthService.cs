using System;
using System.Linq;
using System.Security.Cryptography; 
using System.Text;
using System.Threading.Tasks;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Repositories.Interfaces;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<User> AuthenticateAsync(string login, string password)
        {
            // 1. Хешуємо пароль, який ввів користувач, тим самим способом, що і в DbInitializer
            string passwordHash = HashPassword(password);

            // 2. Шукаємо користувача за логіном і ВЖЕ ЗАХЕШОВАНИМ паролем
            var users = await _unitOfWork.Users.Find(u => u.Login == login && u.PasswordHash == passwordHash);

            return users.FirstOrDefault();
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}