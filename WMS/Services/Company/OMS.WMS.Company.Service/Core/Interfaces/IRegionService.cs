using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OMS.WMS.Company.Data.Filters;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IRegionService
{
    Task<Region> GetRegionById(Guid regionId);
    Task<PageData<Region>> GetRegions(PaginationModel pagination);

    Task<PageData<Region>> GetAllRegions(PaginationModel pagination, GetRegionsFilter filter, CancellationToken token = default);

    Task<IEnumerable<Region>> GetAllActiveRegions();

    Task<IEnumerable<Region>> GetAllActivePrimaryRegions();
}