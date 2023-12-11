using FluentValidation;

namespace OMS.WMS.Company.Data.Validators.Company;

public class CreatePersonRequestValidator : AbstractValidator<BuildingBlocks.Domain.Models.PersonDto>
{
    public CreatePersonRequestValidator()
    {           
        RuleFor(x => x.DesignationId).GreaterThanOrEqualTo(1);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Surname).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TitleId).GreaterThanOrEqualTo(1);
        RuleFor(x => x.DesignationId).GreaterThanOrEqualTo(1);
        RuleFor(x => x.GenderId).GreaterThanOrEqualTo(1);
        RuleFor(x => x.DOB).NotEmpty();       
    }
}