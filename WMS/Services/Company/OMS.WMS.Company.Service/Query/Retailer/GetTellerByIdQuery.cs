namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetTellerByIdQuery(Guid TellerId) : IRequest<OMSResponse>;