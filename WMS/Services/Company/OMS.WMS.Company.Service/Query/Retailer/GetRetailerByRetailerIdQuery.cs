namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetRetailerByRetailerIdQuery(string RetailerId) : IRequest<OMSResponse> { }