namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetTerminalByIdQuery(Guid RetailerTerminalId) : IRequest<OMSResponse>;