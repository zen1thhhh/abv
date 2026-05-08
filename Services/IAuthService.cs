using System.Threading.Tasks;

namespace LurieNikitaMoneyManager.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(string username, string email, string password);

        // Возвращает Id пользователя при успехе или 0 при ошибке
        Task<int> LoginAsync(string username, string password);
    }
}