using OMS.WMS.Company.Data.Requests.Retailer;

namespace OMS.WMS.Company.Service.Command.Retailer;

public record CreateRetailerCommand(CreateRetailerProfileRequest CreateRetailerProfileRequest, Guid CompanyId) : IRequest<OMSResponse> { }