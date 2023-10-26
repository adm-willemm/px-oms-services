
using BuildingBlocks.Domain.Models;
using OMS.WMS.Company.Data.Filters;

namespace OMS.WMS.Company.Service.Query.Retailer;

public record GetAllRetailerProfilesQuery(int Page, int PageSize, GetRetailerProfileFilter filter) : IRequest<OMSResponse>;