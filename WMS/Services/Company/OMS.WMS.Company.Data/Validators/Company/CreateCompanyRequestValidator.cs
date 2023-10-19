using FluentValidation;
using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Data.Validators.Company;

public class CreateCompanyRequestValidator : AbstractValidator<BuildingBlocks.Domain.Models.CompanyDto>
{
    public CreateCompanyRequestValidator()
    {           
        RuleFor(x => x.CompanyTypeId).GreaterThanOrEqualTo(1);
        RuleFor(x => x.CKRegNo).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.TradingAs).NotEmpty().MaximumLength(150);
        RuleFor(x => x.RefCompanyId).MaximumLength(50).When(x => !string.IsNullOrEmpty(x.RefCompanyId) || !string.IsNullOrWhiteSpace(x.RefCompanyId));
        RuleFor(x => x.RegionId).NotEqual(Guid.Empty);
        RuleFor(x => x.BusinessCategory).NotEmpty().MaximumLength(100);
        RuleFor(x => x.VatRegNumber).NotEmpty().MaximumLength(100).When(x => x.IsVatRegistered);
        RuleFor(x => x.TaxName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.MerchantId).NotEmpty().MaximumLength(20);
        RuleFor(x => x.SequenceNumber).MaximumLength(10);
        RuleFor(x => x.LibraryDir).NotEmpty().MaximumLength(150);
        RuleFor(x => x.BBBEECertificateLevel).GreaterThanOrEqualTo(1).When(x => x.BBBEECertificate);
        RuleFor(x => x.BBBEEAffidavitLevel).GreaterThanOrEqualTo(1).When(x => x.BBBEEAffidavit);
        RuleFor(x => x.BBBEECertificateDate).NotEmpty().When(x => x.BBBEECertificate);
        RuleFor(x => x.BBBEECertificateExpiryDate).NotEmpty().When(x => x.BBBEECertificate);
        RuleFor(x => x.BBBEEAffidavitDate).NotEmpty().When(x => x.BBBEEAffidavit);
        RuleFor(x => x.BBBEEAffidavitExpiryDate).NotEmpty().When(x => x.BBBEEAffidavit);
        RuleFor(x => x.BBBEECertificateExpiryDate).GreaterThan(x => x.BBBEECertificateDate).When(x => x.BBBEECertificate);
        RuleFor(x => x.BBBEEAffidavitExpiryDate).GreaterThan(x => x.BBBEEAffidavitDate).When(x => x.BBBEEAffidavit);
        RuleFor(x => x.EvoClientId).MaximumLength(50).When(x => !string.IsNullOrEmpty(x.EvoClientId) || !string.IsNullOrWhiteSpace(x.EvoClientId));
        RuleFor(x => x.EvoIntegrated).MaximumLength(50).When(x => !string.IsNullOrEmpty(x.EvoClientId) || !string.IsNullOrWhiteSpace(x.EvoClientId));
    }
}