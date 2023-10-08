using OMS.WMS.Company.Data.Requests.Retailers;

namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetAllRetailerProfilesQuery(int Page, int PageSize, GetRetailerFilter GetRetailerFilter) : IRequest<OMSResponse>;