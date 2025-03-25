using FluentValidation;

namespace OMS.WMS.Person.Data.Validators.Company;

public class CreateContactDetailRequestValidator : AbstractValidator<BuildingBlocks.Domain.Models.ContactDetailDto>
{
    public CreateContactDetailRequestValidator()
    {           
        RuleFor(x => x.ContactDetailTypeId).GreaterThanOrEqualTo(1);
        RuleFor(x => x.ContactValue).NotEmpty();     
    }
}