using OMS.WMS.Company.Data.Requests.Retailer;

namespace OMS.WMS.Company.Service.Command.Retailer;

public record CreateTellerCommand(CreateTellerRequest CreateTellerRequest) : IRequest<OMSResponse> { }