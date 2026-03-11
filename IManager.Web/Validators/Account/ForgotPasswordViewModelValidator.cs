using FluentValidation;
using IManager.Web.Models.ViewModels.Account;
using System.ComponentModel.DataAnnotations;

namespace IManager.Web.Validators.Account;

public class ForgotPasswordViewModelValidator : AbstractValidator<ForgotPasswordViewModel>
{
    public ForgotPasswordViewModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Digite o e-mail do cadastro.")
            .EmailAddress().WithMessage("E-mail Invalido.");
    }
}