
namespace OMS.WMS.Company.Service.Command.Company;

public record CreateCompanyPersonCommand(Guid companyId, Guid personId) : IRequest<OMSResponse>;