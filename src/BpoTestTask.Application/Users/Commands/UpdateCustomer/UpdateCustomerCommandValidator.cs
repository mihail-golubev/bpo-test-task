using FluentValidation;

namespace BpoTestTask.Application.Users.Commands.UpdateCustomer;

public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(256);

        RuleFor(x => x.LegalAddress)
            .NotEmpty()
            .MaximumLength(512);

        RuleFor(x => x.Permissions)
            .NotEmpty();
    }
}
