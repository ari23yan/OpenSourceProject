using FluentValidation;
using OpenSource.Domain.Dtos.Account;
using OpenSource.Domain.Dtos.Common.ResponseModel;

namespace OpenSource.Presentation.Validators.Authentication
{
    public class AuthenticateValidator : AbstractValidator<AuthenticateDto>
    {
        public AuthenticateValidator()
        {
            RuleFor(x => x.Username).NotNull().NotEmpty().WithMessage(ErrorsMessages.NullInputs);
            RuleFor(x => x.Password).NotNull().NotEmpty().WithMessage(ErrorsMessages.NullInputs); 
        }
    }
}
