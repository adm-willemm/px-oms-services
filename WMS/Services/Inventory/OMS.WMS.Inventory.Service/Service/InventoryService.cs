using BuildingBlocks.Domain.Enums;
using OMS.WMS.Inventory.Service.Models.Input;
using System.Linq.Expressions;

namespace OMS.WMS.Inventory.Service.Service;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Inventory.Data.Filters;
using OMS.WMS.Inventory.Service.Models;
using System;
using System.Collections.Generic;
using Microsoft.Data;
using System.Linq;

public class InventoryService : IInventoryService
{
    private readonly IRepositoryService<Inventory> _inventoryRepository;
    public InventoryService(
        IRepositoryService<Inventory> inventoryRepository
        )
    {
        _inventoryRepository = inventoryRepository;
    }

    public async Task<SpResponse> CreateInventoryAsync(Inventory inventory)
    {
        inventory.Id = Guid.NewGuid();
        inventory.InventoryStatusId = (int)InventoryStatusEnum.Active;
        inventory.Created = DateTimeOffset.Now;
        inventory.CreatedBy = Guid.Empty;
        inventory.Modified = DateTimeOffset.Now;
        inventory.ModifiedBy = Guid.Empty;


        var result = await _inventoryRepository.CreateAsync(inventory);

        return result.GetSpCreateResponse<Inventory>(inventory);
    }

    public async Task<SpResponse> DeleteInventoryAsync(Inventory inventory)
    {
        var result = await _inventoryRepository.UpdateAsync(inventory);
        return result.GetSpDeleteResponse<Inventory>();
    }

    public async Task<Inventory?> GetOneInventoryAsync(Guid inventoryId) 
    {
        var data = await _inventoryRepository.GetOneAsync(x => x.IsActive && !x.IsDeleted && x.Id == inventoryId);
        return data;
    }

    public async Task<Inventory?> GetInventoryByIdAsync(Guid inventoryId)
    {
        var data = await _inventoryRepository.GetSingleAsync(x => x.IsActive && !x.IsDeleted && x.Id == inventoryId, true, includeFunc: query => query.Include(a => a.Product)
                                                                                        .Include(a => a.Warehouse)
                                                                                        .Include(a => a.UOM)
                                                                                        .Include(a => a.InventoryStatus));
        return data;
    }

    public async Task<Inventory?> GetInventoryAsync(Guid inventoryId) 
        => await _inventoryRepository.GetByKeyAsync(
                                        filter: filter => filter.IsActive && filter.Id == inventoryId,
                                        includeFunc: query => query.Include(e => e.Product)
                                                                .Include(e => e.InventoryStatus)
                                                                .Include(e => e.UOM)
                                                                .Include(e => e.Warehouse)
                                                                .Include(e => e.WarehouseLocation));

    public async Task<PageData<Inventory>> GetInventoriesByFilterAsync(PaginationModel Pagination, Data.Filters.InventoryFilter filter, CancellationToken token = default)  
    {
        Expression<Func<Inventory, bool>> query_filter = BuildFilterParams(filter);
        return await _inventoryRepository.GetPagedAsync(
                                Pagination, query_filter,
                                query => query.Include(x => x.Warehouse).Include(x => x.Product),
                                Pagination.SortBy, token);
    }    

    public async Task<SpResponse> UpdateInventoryAsync(Inventory inventory)
    {
        inventory.Modified = DateTimeOffset.Now;
        inventory.ModifiedBy = Guid.Empty;

        var result = await _inventoryRepository.UpdateEntityAsync(inventory);
        return result.GetSpUpdateResponse<Inventory>(inventory);
    }

    public async Task<SpResponse> UpdateInventoryStatusAsync(Inventory inventory)
    {
        var result = await _inventoryRepository.UpdateEntityAsync(inventory);
        return result.GetSpStatusSetResponse<Inventory>(inventory.InventoryStatusId.ToEnumString<InventoryStatusEnum>());
    }

    public async Task<List<Inventory>> GetInventoriesByWarehouseId(Guid warehouseId)
    {
        return await _inventoryRepository.GetAsync(filter: filter => filter.IsActive && filter.WarehouseId == warehouseId);
    }

    private static Expression<Func<Inventory, bool>> BuildFilterParams(Data.Filters.InventoryFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<Inventory, bool>> predicate = e => true;

        if (filter.Id.HasValue && filter.Id != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.Id);
        }
        if (filter.WarehouseId.HasValue && filter.WarehouseId != Guid.Empty)
        {
            predicate = predicate.And(e => e.WarehouseId == filter.WarehouseId);
        }
        if (!string.IsNullOrEmpty(filter.WarehouseDescription))
        {
            predicate = predicate.And(e => e.Warehouse.Description.Contains(filter.WarehouseDescription));
        }

        if (!string.IsNullOrEmpty(filter.ProductDescription))
        {
            predicate = predicate.And(e => e.Product.Description.Contains(filter.ProductDescription));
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

    public async Task<SpResponse> CreateParentCompositeInventoryAsync(Guid ParentInventoryId, Guid ChildInventoryId)
    {
        var parentInventory = await _inventoryRepository.GetOneAsync(c => c.Id == ParentInventoryId);
        var childInventory = await _inventoryRepository.GetOneAsync(c => c.Id == ChildInventoryId);

        if (parentInventory.IsComposite)
            parentInventory.ChildInventories.Add(childInventory);

        var result = await _inventoryRepository.UpdateEntityAsync(parentInventory);
        return result.GetSpUpdateResponse<Inventory>();
    }

    public async Task<SpResponse> CreateChildCompositeInventoryAsync(Guid ChildInventoryId, Guid ParentInventoryId)
    {
        var childInventory = await _inventoryRepository.GetOneAsync(c => c.Id == ChildInventoryId);
        var parentInventory = await _inventoryRepository.GetOneAsync(c => c.Id == ParentInventoryId);

        if (parentInventory.IsComposite)
            childInventory.ParentInventories.Add(parentInventory);

        var result = await _inventoryRepository.UpdateEntityAsync(childInventory);
        return result.GetSpUpdateResponse<Inventory>();
    }

    public async Task<IEnumerable<Inventory>> GetChildInventoriesByParentId(Guid ParentInventoryId)
    {
        var parentInventory = await _inventoryRepository.GetByKeyAsync(
                                    filter: filter => filter.Id == ParentInventoryId,
                                    includeFunc: query => query.Include(e => e.ChildInventories));

        List<Guid> listChildInventoriesIds = new List<Guid>();
        listChildInventoriesIds = parentInventory.ChildInventories.Select(x => x.Id).ToList();

        var childInventories = await _inventoryRepository.GetAsync(
                                    filter: filter => listChildInventoriesIds.Contains(filter.Id),
                                    includeFunc: query => query.Include(x => x.Warehouse).Include(x => x.Product).Include(e => e.ChildInventories));

        return childInventories;
    }

    public async Task<IEnumerable<Inventory>> GetParentInventoriesByChildId(Guid ChildInventoryId)
    {
        var childInventory = await _inventoryRepository.GetByKeyAsync(
                                    filter: filter => filter.Id == ChildInventoryId,
                                    includeFunc: query => query
                                                            .Include(e => e.ParentInventories));
        List<Guid> listParentInventoriesIds = new List<Guid>();
        listParentInventoriesIds = childInventory.ParentInventories.Select(x => x.Id).ToList();

        var parentInventories = await _inventoryRepository.GetAsync(
                                    filter: filter => listParentInventoriesIds.Contains(filter.Id),
                                    includeFunc: query => query.Include(x => x.Warehouse).Include(x => x.Product).Include(e => e.ChildInventories)
                                                            .Include(e => e.ParentInventories));

        return parentInventories;
    }
}