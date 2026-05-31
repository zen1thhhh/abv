using System.Threading.Tasks;

namespace ArturAyrapetyanMoneyManager.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(string username, string email, string password);

        Task<int> LoginAsync(string username, string password);
    }
}