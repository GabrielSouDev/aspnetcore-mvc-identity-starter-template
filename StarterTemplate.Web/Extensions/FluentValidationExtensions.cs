using FluentValidation;
using FluentValidation.AspNetCore;
using StarterTemplate.Web.Validators.Account;

namespace StarterTemplate.Web.Extensions;

public static class FluentValidationExtensions
{
    public static void AddFluentValidation(this WebApplicationBuilder builder)
    {
        builder.Services.AddFluentValidationAutoValidation();

        builder.Services.AddValidatorsFromAssemblyContaining<AccountDetailsViewModelValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<ChangeEmailViewModelValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<ChangePasswordViewModelValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<ForgotPasswordViewModelValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<LoginViewModelValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<RegisterViewModelValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<ResetPasswordViewModelValidator>();
    }
}
