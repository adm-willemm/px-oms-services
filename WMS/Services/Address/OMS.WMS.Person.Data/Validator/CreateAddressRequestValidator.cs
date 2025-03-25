using FluentValidation;

namespace OMS.WMS.Address.Data.Validators.Company;

public class CreateAddressRequestValidator : AbstractValidator<BuildingBlocks.Domain.Models.AddressDto>
{
    public CreateAddressRequestValidator()
    {           
        //RuleFor(x => x.DesignationId).GreaterThanOrEqualTo(1);
        //RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        //RuleFor(x => x.Surname).NotEmpty().MaximumLength(50);
        //RuleFor(x => x.TitleId).GreaterThanOrEqualTo(1);
        //RuleFor(x => x.DesignationId).GreaterThanOrEqualTo(1);
        //RuleFor(x => x.GenderId).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Line1).NotEmpty();       
    }
}