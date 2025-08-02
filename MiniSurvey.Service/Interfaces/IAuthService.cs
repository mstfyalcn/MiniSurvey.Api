using MiniSurvey.Data.Models.Entities;
using MiniSurvey.Data.Models.Results;
namespace MiniSurvey.Service.Interfaces
{
    public interface IAuthService
    {
        Task<RegisterResult> LoginAsync(string username, string password);
        Task<RegisterResult> RegisterAsync(User newUser);
    }
}
