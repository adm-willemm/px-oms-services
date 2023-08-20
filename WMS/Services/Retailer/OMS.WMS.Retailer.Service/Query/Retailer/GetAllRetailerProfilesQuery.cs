using OMS.WMS.Retailer.Data.Requests.Retailers;

namespace OMS.WMS.Retailer.Service.Query.Retailer;

public record GetAllRetailerProfilesQuery(int Page, int PageSize, GetRetailerFilter GetRetailerFilter) : IRequest<OMSResponse>;