using StarterTemplate.Web.Interfaces.Persistence;
using StarterTemplate.Web.Interfaces.Repositories;
using StarterTemplate.Web.Interfaces.Services;
using StarterTemplate.Web.Models.Consts;
using StarterTemplate.Web.Models.Entities.User;
using StarterTemplate.Web.Models.Shared;
using StarterTemplate.Web.Models.ViewModels.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace StarterTemplate.Web.Services;

public class AccountService : IAccountService
{
    private readonly SignInManager<User> _signInManager;
    private readonly UserManager<User> _userManager;
    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailSender<User> _emailSender;

    public AccountService(SignInManager<User> signInManager, UserManager<User> userManager, IUserProfileRepository userProfileRepository, IUnitOfWork unitOfWork, IEmailSender<User> emailSender)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _userProfileRepository = userProfileRepository;
        _unitOfWork = unitOfWork;
        _emailSender = emailSender;
    }

    #region Registro e Confirmação de E-mail

    public async Task<Result> RegisterAsync(RegisterViewModel model)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var user = new User { UserName = model.Email, Email = model.Email, PhoneNumber = model.PhoneNumber };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                await _unitOfWork.RollbackAsync();
                return Result.Fail(result.Errors.Select(r => r.Description));
            }

            var userProfile = new UserProfile()
            {
                Id = user.Id,
                FullName = model.FullName,
                DocumentNumber = model.DocumentNumber,
                BirthDate = model.BirthDate
            };
            await _userProfileRepository.AddAsync(userProfile);

            await _userManager.AddClaimsAsync(user, new List<Claim>
            {
                new("FullName", userProfile?.FullName ?? "")
            });

            await _userManager.AddToRoleAsync(user, Role.User);

            await _unitOfWork.CommitAsync();
            return Result.Ok();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            return Result.Fail("Erro ao criar conta. Tente novamente.");
        }
    }

    public async Task<string> GenerateConfirmationTokenAsync(User user)
        => await _userManager.GenerateEmailConfirmationTokenAsync(user);

    public async Task SendConfirmationEmailAsync(User user, string link)
        => await _emailSender.SendConfirmationLinkAsync(user, user.Email!, link);

    public async Task<Result> ConfirmEmailAsync(Guid userId, string token)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return Result.Fail("Usuário não encontrado.");

        var result = await _userManager.ConfirmEmailAsync(user, token);

        if (!result.Succeeded)
            return Result.Fail(result.Errors.Select(r => r.Description));

        return Result.Ok();
    }

    #endregion

    #region Login e Logout

    public async Task<Result> LoginAsync(string email, string password)
    {
        var result = await _signInManager.PasswordSignInAsync(email, password, true, true);

        if (!result.Succeeded)
        {
            if (result.IsLockedOut)
                return Result.Fail("Conta bloqueada. Tente novamente mais tarde.");
            if (result.IsNotAllowed)
                return Result.Fail("Confirme seu e-mail antes de fazer login.");
            return Result.Fail("E-mail ou senha inválidos.");
        }

        return Result.Ok();
    }

    public async Task LogoutAsync()
        => await _signInManager.SignOutAsync();

    #endregion

    #region Recuperação de Senha

    public async Task<string> GenerateResetPasswordTokenAsync(User user)
        => await _userManager.GeneratePasswordResetTokenAsync(user);

    public async Task SendResetPasswordEmailAsync(User user, string link)
        => await _emailSender.SendPasswordResetLinkAsync(user, user.Email!, link);

    public async Task<Result> ConfirmResetPasswordTokenAsync(ResetPasswordViewModel model)
    {
        var user = await GetByEmailAsync(model.Email);
        if (user == null)
            return Result.Fail("Usuário não encontrado.");

        var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);

        if (!result.Succeeded)
            return Result.Fail(result.Errors.Select(r => r.Description));

        return Result.Ok();
    }

    #endregion

    #region Perfil

    public async Task<User?> GetByEmailAsync(string email)
        => await _userManager.Users
        .FirstOrDefaultAsync(u => u.NormalizedEmail == email.ToUpperInvariant());

    public async Task<User?> GetByIdAsync(string userId)
    => await _userManager.FindByIdAsync(userId);

    public async Task<AccountDetailsViewModel?> GetAccountDetailsViewModelByEmail(string email)
    {
        var user = await GetByEmailAsync(email) ?? throw new ArgumentException("Usuário não encontrado!");

        var userProfile = await _userProfileRepository.GetByIdAsync(user.Id)
            ?? throw new ArgumentException("Usuário não encontrado!");

        return new AccountDetailsViewModel()
        {
            FullName = userProfile.FullName,
            DocumentNumber = userProfile.DocumentNumber,
            BirthDate = userProfile.BirthDate,
            PhoneNumber = user.PhoneNumber
        };
    }

    public async Task<Result> EditDetailsAsync(string email, AccountDetailsViewModel model)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var user = await GetByEmailAsync(email);
            if (user == null)
                return Result.Fail("Usuário não encontrado.");

            user.PhoneNumber = model.PhoneNumber;
            await _userManager.UpdateAsync(user);

            var userProfile = await _userProfileRepository.GetByIdAsync(user.Id);
            userProfile!.FullName = model.FullName;
            userProfile.BirthDate = model.BirthDate;
            await _userProfileRepository.UpdateAsync(userProfile);

            var oldClaim = (await _userManager.GetClaimsAsync(user))
                .FirstOrDefault(c => c.Type == "FullName");

            if (oldClaim != null)
                await _userManager.ReplaceClaimAsync(user, oldClaim, new Claim("FullName", model.FullName));
            else
                await _userManager.AddClaimAsync(user, new Claim("FullName", model.FullName));

            await _unitOfWork.CommitAsync();
            return Result.Ok();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            return Result.Fail("Erro ao atualizar perfil. Tente novamente.");
        }
    }

    #endregion

    #region Troca de E-mail

    public Task<string> GenerateChangeEmailTokenAsync(User user, string newEmail)
        => _userManager.GenerateChangeEmailTokenAsync(user, newEmail);

    public async Task SendChangeEmailLinkAsync(User user, string newEmail, string link)
        => await _emailSender.SendConfirmationLinkAsync(user, newEmail, link);

    public async Task<Result> ConfirmChangeEmailAsync(string currentEmail, string newEmail, string token)
    {
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.NormalizedEmail == currentEmail.ToUpperInvariant());
        if (user == null)
            return Result.Fail("Usuário não encontrado.");

        var result = await _userManager.ChangeEmailAsync(user, newEmail, token);
        if (!result.Succeeded)
            return Result.Fail(result.Errors.Select(e => e.Description));

        await _userManager.SetUserNameAsync(user, newEmail);
        return Result.Ok();
    }
    #endregion

    #region Troca de Senha

    public async Task<Result> ChangePasswordAsync(string email, ChangePasswordViewModel model)
    {
        var user = await GetByEmailAsync(email);
        if (user == null)
            return Result.Fail("Usuário não encontrado.");

        var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);

        if (!result.Succeeded)
            return Result.Fail(result.Errors.Select(r => r.Description));

        return Result.Ok();
    }

    #endregion
}