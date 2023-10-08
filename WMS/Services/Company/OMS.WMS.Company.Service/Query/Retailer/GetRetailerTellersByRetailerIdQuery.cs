namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetRetailerTellersByRetailerIdQuery(Guid RetailerId) : IRequest<OMSResponse>;