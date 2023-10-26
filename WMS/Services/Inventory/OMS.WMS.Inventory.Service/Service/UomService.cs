using System.Linq.Expressions;

namespace OMS.WMS.Inventory.Service.Service;
using BuildingBlocks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Inventory.Service.Models.Input;

public class UomService : IUomService
{
    private readonly IRepositoryService<UOM> _uomRepository; 
    public UomService(
        IRepositoryService<UOM> uomRepository
        )
    {
        _uomRepository = uomRepository;        
    }

    public async Task<SpResponse> CreateUomAsync(UOM uom)
    {
        var result = await _uomRepository.CreateAsync(uom);
        return result.GetSpCreateResponse<UOM>();
    }

    public async Task<UOM?> GetUomByIdAsync(int uomId)
    {
        var data = await _uomRepository.GetSingleAsync(x => x.IsActive && x.Id == uomId, true);
        return data;
    }

    public async Task<UOM?> GetUomAsync(int uomId)  
    {
        var uom = await _uomRepository.GetByKeyAsync(
                        filter => filter.IsActive && filter.Id == uomId,
                        includeFunc: query => query.Include(e => e.UOMCategory)
        );
        return uom;
    }
    public async Task<List<UOM>?> GetUomsByCategoryIdAsync(int uomCategoryId)    
    {
        return await _uomRepository.GetAsync(
                        filter => filter.IsActive && filter.UOMCategoryId == uomCategoryId,
                        includeFunc: query => query.Include(e => e.UOMCategory));
    }

    public async Task<PageData<UOM>> GetUomsByFilterAsync(UomFiltersInputModel filters)  
    {
        Expression<Func<UOM, bool>> filter = p => p.IsActive;

        if (!string.IsNullOrWhiteSpace(filters.Search))
        { 
            filter = filter.And(p => p.Description.Contains(filters.Search));
        }

        // Include related entities in the query
        var uoms = await _uomRepository.GetPagedAsync(
                            pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
                            filter: filter,
                            includeFunc: query => query.Include(e => e.UOMCategory));

        return uoms;
    }

    public async Task<SpResponse> UpdateUomAsync(UOM uom)
    {
        var result = await _uomRepository.UpdateEntityAsync(uom);
        return result.GetSpUpdateResponse<UOM>();
    }
}