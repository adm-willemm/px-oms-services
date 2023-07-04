using FluentValidation;
using OMS.WMS.Retailer.Data.Requests;

namespace OMS.WMS.Retailer.Data.Validators;

public class CreateTerminalRequestValidator : AbstractValidator<CreateTerminalRequest>
{
    public CreateTerminalRequestValidator()
    {
        RuleFor(x => x.Make).NotEmpty();
        RuleFor(x => x.Model).NotEmpty();
        RuleFor(x => x.SerialNumber).NotEmpty();
    }
}