namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetRetailerTellersByRetailerIdQuery(Guid RetailerId, int Page, int PageSize) : IRequest<OMSResponse>;