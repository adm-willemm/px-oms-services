using System.Linq.Expressions;

namespace OMS.WMS.Inventory.Service.Service;
using BuildingBlocks.Domain.Entities;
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
        Expression<Func<UOM, bool>> filter = p => (p.IsActive && p.Id == uomId);

        // Include related entities in the query
        var uom = await _uomRepository.GetByIdAsync(
            filter,
            includeProperties: "UOMCategory"
        );
        return uom;
    }
    public async Task<UOM?> GetUomByCategoryIdAsync(int categoryId)   
    {
        Expression<Func<UOM, bool>> filter = p => (p.IsActive && p.UOMCategoryId == categoryId);

        // Include related entities in the query
        var uom = await _uomRepository.GetByIdAsync(
            filter,
            includeProperties: "UOMCategory"
        );
        return uom;
    }

    public async Task<PageData<UOM>> GetUomsByFilterAsync(UomFiltersInputModel filters)  
    {
        Expression<Func<UOM, bool>> filter = p => (p.IsActive);

        if (!string.IsNullOrWhiteSpace(filters.Search))
        { 
            filter = filter.And(p => p.Description.Contains(filters.Search));
        }

        // Include related entities in the query
        var uoms = await _uomRepository.GetFilteredAndPagedAsync(
            filter,
            filters.PageNumber,
            filters.PageSize,
            includeProperties: "UOMCategory",
            "Created"
        );

        return uoms;
    }

    public async Task<SpResponse> UpdateUomAsync(UOM uom)
    {
        var result = await _uomRepository.UpdateEntityAsync(uom);
        return result.GetSpUpdateResponse<UOM>();
    }
}