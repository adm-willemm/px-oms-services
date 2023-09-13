using FluentValidation;
using OMS.WMS.Retailer.Data.Requests.Contact;

namespace OMS.WMS.Retailer.Data.Validators.Contacts;

public class UpdateAddressRequestValidator : AbstractValidator<UpdateAddressRequest>
{
    public UpdateAddressRequestValidator()
    {
        RuleFor(x => x.AddressTypeId).GreaterThan(0);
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