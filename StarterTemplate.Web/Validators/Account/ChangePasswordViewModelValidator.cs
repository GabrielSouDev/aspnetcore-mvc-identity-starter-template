using FluentValidation;
using StarterTemplate.Web.Models.ViewModels.Account;
using System.ComponentModel.DataAnnotations;

namespace StarterTemplate.Web.Validators.Account;

public class ChangePasswordViewModelValidator : AbstractValidator<ChangePasswordViewModel>
{
    public ChangePasswordViewModelValidator()
    {
        RuleFor(x => x.OldPassword)
            .NotEmpty().WithMessage("A senha antiga é obrigatória");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("A nova senha é obrigatória");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("Confirme a nova senha")
            .Equal(x => x.NewPassword).WithMessage("A senhas não coincidem");
    }
}
