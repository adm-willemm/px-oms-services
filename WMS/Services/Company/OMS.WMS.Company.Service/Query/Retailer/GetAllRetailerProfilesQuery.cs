
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetAllRetailerProfilesQuery(int Page, int PageSize, GetRetailerProfileFilter filter) : IRequest<OMSResponse>;