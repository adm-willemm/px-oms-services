using FluentValidation;
using OMS.WMS.Retailer.Data.Requests.Contact;

namespace OMS.WMS.Retailer.Data.Validators.Contacts;

public class UpdatePersonRequestValidator : AbstractValidator<UpdatePersonRequest>
{
    public UpdatePersonRequestValidator()
    {
        RuleFor(x => x.TitleId).GreaterThan(0);
        RuleFor(x => x.GenderId).GreaterThan(0);
        RuleFor(x => x.DesignationId).GreaterThan(0);
        RuleFor(x => x.FirstName).NotEmpty();
        RuleFor(x => x.Surname).NotEmpty();
        RuleFor(x => x.OtherName).NotEmpty();
        RuleFor(x => x.IDNumber).NotEmpty();
        RuleFor(x => x.PassportNumber).NotEmpty();
        RuleFor(x => x.EmployeeNumber).NotEmpty();
        RuleFor(x => x.Department).NotEmpty();
    }
}