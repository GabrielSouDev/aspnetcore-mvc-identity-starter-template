using FluentValidation;
using IManager.Web.Models.ViewModels.Account;
using System.ComponentModel.DataAnnotations;

namespace IManager.Web.Validators.Account;

public class ChangeEmailViewModelValidator : AbstractValidator<ChangeEmailViewModel>
{
    public ChangeEmailViewModelValidator()
    {
        RuleFor(x => x.NewEmail)
            .NotEmpty().WithMessage("O e-mail é obrigatório")
            .EmailAddress().WithMessage("Digite um e-mail válido");
    }
}
