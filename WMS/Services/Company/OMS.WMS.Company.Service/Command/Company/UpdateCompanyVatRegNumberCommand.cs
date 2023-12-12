
namespace OMS.WMS.Company.Service.Command.Company;

public record UpdateCompanyVatRegNumberCommand(Guid CompanyId, string VatRegNumber) : IRequest<OMSResponse>;