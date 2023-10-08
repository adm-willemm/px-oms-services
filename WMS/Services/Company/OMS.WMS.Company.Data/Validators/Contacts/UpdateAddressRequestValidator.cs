using FluentValidation;
using OMS.WMS.Company.Data.Requests.Contact;

namespace OMS.WMS.Company.Data.Validators.Contacts;

public class UpdateAddressRequestValidator : AbstractValidator<UpdateAddressRequest>
{
    public UpdateAddressRequestValidator()
    {           
        RuleFor(x => x.PostalCode).NotEmpty();
        RuleFor(x => x.City).NotEmpty();
        RuleFor(x => x.Line1).NotEmpty();
        RuleFor(x => x.GPSCoOrdinates).NotEmpty();
        RuleFor(x => x.Line2).NotEmpty();
        RuleFor(x => x.Line3).NotEmpty();
        RuleFor(x => x.Line4).NotEmpty();
        RuleFor(x => x.LinkId).NotEmpty();
    }
}