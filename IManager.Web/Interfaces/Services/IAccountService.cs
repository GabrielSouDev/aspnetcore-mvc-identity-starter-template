using IManager.Web.Models.Entities.User;
using IManager.Web.Models.Shared;
using IManager.Web.Models.ViewModels.Account;

namespace IManager.Web.Interfaces.Services;

public interface IAccountService
{
    Task<Result> RegisterAsync(RegisterViewModel model);
    Task<Result> LoginAsync(string email, string password);
    Task LogoutAsync();
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(string userId);
    Task<string> GenerateConfirmationTokenAsync(User user);
    Task SendConfirmationEmailAsync(User user, string link);
    Task<Result> ConfirmEmailAsync(Guid userId, string token);
    Task<string> GenerateResetPasswordTokenAsync(User user);
    Task SendResetPasswordEmailAsync(User user, string link);
    Task<Result> ConfirmResetPasswordTokenAsync(ResetPasswordViewModel model);
    Task<string> GenerateChangeEmailTokenAsync(User user, string newEmail);
    Task<Result> ConfirmChangeEmailAsync(string currentEmail, string newEmail, string token);
    Task SendChangeEmailLinkAsync(User user, string newEmail, string link);
    Task<AccountDetailsViewModel?> GetAccountDetailsViewModelByEmail(string email);
    Task<Result> EditDetailsAsync(string email, AccountDetailsViewModel model);
    Task<Result> ChangePasswordAsync(string email, ChangePasswordViewModel model);
}