using OMS.WMS.Retailer.Data.Requests.Retailer;

namespace OMS.WMS.Retailer.Service.Command.Retailer;

public record CreateRetailerCommand(CreateRetailerProfileRequest CreateRetailerProfileRequest, Guid CompanyId) : IRequest<OMSResponse> { }