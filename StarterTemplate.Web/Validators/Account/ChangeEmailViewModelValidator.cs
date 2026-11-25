using FluentValidation;
using StarterTemplate.Web.Models.ViewModels.Account;
using System.ComponentModel.DataAnnotations;

namespace StarterTemplate.Web.Validators.Account;

public class ChangeEmailViewModelValidator : AbstractValidator<ChangeEmailViewModel>
{
    public ChangeEmailViewModelValidator()
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty().WithMessage("O e-mail é obrigatório")
            .EmailAddress().WithMessage("Digite um e-mail válido");
    }
}
