using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IProvinceService
{
    Task<Province> GetProvinceById(int regionId);
    Task<PageData<Province>> GetProvinces(PaginationModel pagination);
}