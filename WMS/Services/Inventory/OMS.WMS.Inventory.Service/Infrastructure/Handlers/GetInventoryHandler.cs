
using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.Extensions;
using OMS.WMS.Inventory.Service.Infrastructure.Queries;
using OMS.WMS.Inventory.Service.Models;
using System.Linq.Expressions;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers;

public class GetInventoryHandler : IRequestHandler<Queries.GetInventoryQuery, OMSResponse>
{
    private readonly IRepositoryService<BuildingBlocks.Domain.Entities.Inventory> _inventoryService;

    public GetInventoryHandler(IRepositoryService<BuildingBlocks.Domain.Entities.Inventory> inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(GetInventoryQuery query, CancellationToken cancellationToken)
    {
        Expression<Func<BuildingBlocks.Domain.Entities.Inventory, bool>> query_filter = BuildFilterParams(query.filter);
        var response = await _inventoryService.GetPagedAsync(query.pagination, query_filter, query => query.ExtendInventoriesIncludes(), orderBy: query.pagination.SortBy);
        var data = response.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.InventoryResponse>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        data = data,
                        RecordCount = response.TotalCount,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.pagination.PageSize)
                    });

    }

    private static Expression<Func<BuildingBlocks.Domain.Entities.Inventory, bool>> BuildFilterParams(InventoryFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<BuildingBlocks.Domain.Entities.Inventory, bool>> predicate = e => true;

        if (filter.Id.HasValue && filter.Id != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.Id);
        }
        if (filter.WarehouseId.HasValue && filter.WarehouseId != Guid.Empty)
        {
            predicate = predicate.And(e => e.WarehouseId == filter.WarehouseId);
        }
        if (filter.ProductId.HasValue && filter.ProductId != Guid.Empty)
        {
            predicate = predicate.And(e => e.ProductId == filter.ProductId);
        }
        if (filter.IsDiscontinued.HasValue)
        {
            predicate = predicate.And(e => e.IsDiscontinued == filter.IsDiscontinued);
        }
        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive);
        }
        if (filter.InventoryStatusId != null && filter.InventoryStatusId.Length > 0 && filter.InventoryStatusId.All(e => e != 0))
        {
            predicate = predicate.And(e => filter.InventoryStatusId.Contains(e.InventoryStatusId));
        }
        if (filter.DatePurchased != null && filter.DatePurchased.Length == 2)
        {
            if (filter.DatePurchased[0] < filter.DatePurchased[1])
                predicate = predicate.And(e => e.DatePurchased >= filter.DatePurchased[0] & e.DatePurchased <= filter.DatePurchased[1]);
            else
                predicate = predicate.And(e => e.DatePurchased >= filter.DatePurchased[1] & e.DatePurchased <= filter.DatePurchased[0]);
        }
        if (filter.InvoiceAmount != null && filter.InvoiceAmount.Length == 2 && filter.InvoiceAmount.All(e => e != 0))
        {
            if (filter.InvoiceAmount[0] < filter.InvoiceAmount[1])
                predicate = predicate.And(e => e.InvoiceAmount >= filter.InvoiceAmount[0] & e.InvoiceAmount <= filter.InvoiceAmount[1]);
            else
                predicate = predicate.And(e => e.InvoiceAmount >= filter.InvoiceAmount[1] & e.InvoiceAmount <= filter.InvoiceAmount[0]);
        }
        if (filter.UnitPrice != null && filter.UnitPrice.Length == 2 && filter.UnitPrice.All(e => e != 0))
        {
            if (filter.UnitPrice[0] < filter.UnitPrice[1])
                predicate = predicate.And(e => e.UnitPrice >= filter.UnitPrice[0] & e.UnitPrice <= filter.UnitPrice[1]);
            else
                predicate = predicate.And(e => e.UnitPrice >= filter.UnitPrice[1] & e.UnitPrice <= filter.UnitPrice[0]);
        }
        if (!string.IsNullOrEmpty(filter.SerialNumber))
        {
            predicate = predicate.And(e => e.SerialNumber.Contains(filter.SerialNumber));
        }
        if (!string.IsNullOrEmpty(filter.PONumber))
        {
            predicate = predicate.And(e => e.PONumber.Contains(filter.PONumber));
        }
        if (!string.IsNullOrEmpty(filter.InvoiceNumber))
        {
            predicate = predicate.And(e => e.InvoiceNumber.Contains(filter.InvoiceNumber));
        }
        if (!string.IsNullOrEmpty(filter.Notes))
        {
            predicate = predicate.And(e => e.Notes.Contains(filter.Notes));
        }

        return predicate;
    }
}
