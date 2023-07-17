using OMS.WMS.Retailer.Data.Requests.Retailer;

namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record CreateTellerCommand(List<CreateTellerRequest> CreateTellerRequest, Guid RetailerId) : IRequest<BaseApiResponse<bool>> { }