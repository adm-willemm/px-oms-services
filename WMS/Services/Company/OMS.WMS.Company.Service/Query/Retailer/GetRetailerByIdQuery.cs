namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetRetailerByIdQuery(Guid Id) : IRequest<OMSResponse> { }