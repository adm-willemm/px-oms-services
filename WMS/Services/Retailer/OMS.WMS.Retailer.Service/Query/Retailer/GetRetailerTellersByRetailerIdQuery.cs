namespace OMS.WMS.Retailer.Service.Query.Retailer;

public record GetRetailerTellersByRetailerIdQuery(Guid RetailerId) : IRequest<OMSResponse>;