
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

    private static Expression<Func<BuildingBlocks.Domain.Entities.Inventory, bool>> BuildFilterParams(Data.Filters.InventoryFilter filter)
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

        if (filter.DatePurchased != null)
        {
            int counter = 0;
            foreach (var datePurchased in filter.DatePurchased)
            {
                var dayAddOffset = datePurchased.Value.AddDays(1); //DateTimeOffset

                if (counter > 0)
                {
                    predicate = predicate.Or(e => e.DatePurchased >= datePurchased & e.DatePurchased < dayAddOffset);

                }
                else
                {
                    predicate = predicate.And(e => e.DatePurchased >= datePurchased & e.DatePurchased < dayAddOffset);
                }
                counter++;
            }
        }

        if (filter.InvoiceAmount != null)
        {
            int counter = 0;
            foreach (var invoiceAmount in filter.InvoiceAmount)
            {
                if (counter > 0)
                {
                    predicate = predicate.Or(e => e.InvoiceAmount >= invoiceAmount & e.InvoiceAmount <= invoiceAmount);

                }
                else
                {
                    predicate = predicate.And(e => e.InvoiceAmount >= invoiceAmount & e.InvoiceAmount <= invoiceAmount);
                }
                counter++;
            }
        }

        if (filter.UnitPrice != null)
        {
            int counter = 0;
            foreach (var unitPrice in filter.UnitPrice)
            {
                if (counter > 0)
                {
                    predicate = predicate.Or(e => e.UnitPrice >= unitPrice & e.UnitPrice <= unitPrice);

                }
                else
                {
                    predicate = predicate.And(e => e.UnitPrice >= unitPrice & e.UnitPrice <= unitPrice);
                }
                counter++;
            }        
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

        if (filter.IsComposite.HasValue)
        {
            predicate = predicate.And(e => e.IsComposite == filter.IsComposite);
        }

        return predicate;
    }
}
