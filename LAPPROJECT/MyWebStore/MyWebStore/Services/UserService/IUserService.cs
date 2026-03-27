
namespace MyWebStore.Services.Auth;

using MyWebStore.Models.ViewModel;

public interface IUserService
{
 Task<bool> LoginAsync(LoginViewModel model);
 Task<bool> RegisterAsync(RegisterViewModel model);
}