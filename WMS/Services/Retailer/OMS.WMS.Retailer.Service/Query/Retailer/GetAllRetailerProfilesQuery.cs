namespace OMS.WMS.Retailer.Service.Query.Retailer;

public record GetAllRetailerProfilesQuery(int Page, int PageSize) : IRequest<OMSResponse>;