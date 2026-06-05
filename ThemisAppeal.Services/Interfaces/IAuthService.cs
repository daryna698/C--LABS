using System.Threading.Tasks;
using ThemisAppeal.Domain.Entities;

namespace ThemisAppeal.Services.Interfaces
{
    public interface IAuthService
    {
        // Ось цього рядка не вистачає:
        Task<User> AuthenticateAsync(string login, string password);
    }
}