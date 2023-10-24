using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IRegionService
{
    Task<Region> GetRegionById(Guid regionId);
    Task<PageData<Region>> GetRegions(PaginationModel pagination);
}