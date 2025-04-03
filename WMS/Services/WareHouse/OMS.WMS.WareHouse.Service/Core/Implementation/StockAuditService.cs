
using System.Linq.Expressions;

namespace OMS.WMS.WareHouse.Service.Core.Implementation;

using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

using OMS.WMS.WareHouse.Service.Core.Interfaces;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Domain.Filters;
using System.Collections.Generic;
using System.ComponentModel.Design;
using OMS.WMS.Data;
using Microsoft.EntityFrameworkCore;
using Mapster;
using System.Data.Common;
using System.Data;
using System.Runtime.Intrinsics.Arm;
using BuildingBlocks.Domain.Enums;
using OMS.WMS.Warehouse.Domain.Models.Requests;

public class StockAuditService : IStockAuditService
{
    private readonly IRepositoryService<StockAudit> _repositoryService;
    private readonly OMSWMSDbContext context;
    private readonly IRepositoryService<StockAuditStatusChange> _stockAuditStatusChangeRepository;

    public StockAuditService(IRepositoryService<StockAudit> repositoryService, OMSWMSDbContext ctx, IRepositoryService<StockAuditStatusChange> stockAuditStatusChangeRepository)
    {
        _repositoryService = repositoryService;
        context = ctx;
        _stockAuditStatusChangeRepository = stockAuditStatusChangeRepository;
    }

    public async Task<StockAudit> CreateStockAudit(StockAudit model)
    {
        model.Id = Guid.NewGuid();
        model.StockAuditStatusId = (int)StockAuditStatusEnum.New;

        if (model.StockAuditTypeId == (int)StockAuditTypeEnum.RetailerAudit)
        {
            if (model.WarehouseId == null)
            {
                var warehouseType = await context.WarehouseTypes.FirstOrDefaultAsync(x => x.Code == "RET");

                var retailer = await context.RetailerProfiles.FirstOrDefaultAsync(x => x.RetailerId == model.RetailerId);
                var warehouse = await context.Warehouses.FirstOrDefaultAsync(c => c.CompanyId == retailer.CompanyId 
                && c.WarehouseTypeId == warehouseType.Id);

                if (warehouse != null)
                    model.WarehouseId = warehouse.Id;
            }
        }

        var instance = await this.context.StockAudits.FirstOrDefaultAsync(m => m.Id == model.Id);
        if (instance == null)
        {
            this.context.StockAudits.Add(model);
            if (await this.context.SaveChangesAsync() == 1)
            {
                var statusChange = new StockAuditStatusChange
                {
                    StockAuditId = model.Id,
                    StockAuditStatusId = model.StockAuditStatusId,
                    Created = model.Created,
                    CreatedBy = model.CreatedBy,
                    AssignedToId = model.AssignedToId
                };

                _ = await _stockAuditStatusChangeRepository.InsertAsync(statusChange);
            }

            return model;
        }

        throw new InvalidDataException("An existing record match was found, insert failed!");
    }


    public async Task<PageData<StockAudit>> GetAllStockAudits(PaginationModel paginationModel, GetStockAuditsFilter filter)
    {
        Expression<Func<StockAudit, bool>> query_filter = BuildFilterParams(filter);
        return await _repositoryService.GetPagedAsync(paginationModel, query_filter, query => query.ExtendStockAuditIncludes(),
                                                        ((paginationModel.SortBy != string.Empty) ? paginationModel.SortBy : "Created|desc"));
    }
    private static Expression<Func<StockAudit, bool>> BuildFilterParams(GetStockAuditsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<StockAudit, bool>> predicate = e => true;

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>

                e.Warehouse.Description.Contains(filter.TryMatch) ||
                e.CRMTeam.Description.Contains(filter.TryMatch));
        }

        if (!string.IsNullOrEmpty(filter.RetailerId))
        {
            predicate = predicate.And(e => e.RetailerId == filter.RetailerId);
        }

        if (filter.StockAuditStatusId.HasValue && filter.StockAuditStatusId >= 0)
        {
            predicate = predicate.And(e => e.StockAuditStatusId == filter.StockAuditStatusId.Value);
        }

        if (filter.StockAuditTypeId.HasValue && filter.StockAuditTypeId >= 0)
        {
            predicate = predicate.And(e => e.StockAuditTypeId == filter.StockAuditTypeId.Value);
        }

        if (filter.WarehouseId.HasValue && filter.WarehouseId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.WarehouseId == filter.WarehouseId.Value);
        }

        if (filter.RegionId.HasValue && filter.RegionId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.Warehouse.Region.Id == filter.RegionId.Value);
        }

        if (!string.IsNullOrEmpty(filter.RegionName))
        {
            predicate = predicate.And(e => e.Warehouse.Region.Description.Contains(filter.RegionName));
        }

        if (!string.IsNullOrEmpty(filter.WarehouseName))
        {
            predicate = predicate.And(e => e.Warehouse.Description.Contains(filter.WarehouseName));
        }

        if (filter.WarehouseTypeId.HasValue && filter.WarehouseTypeId >= 0)
        {
            predicate = predicate.And(e => e.Warehouse.WarehouseTypeId == filter.WarehouseTypeId.Value);
        }

        if (filter.AssignedToId.HasValue && filter.AssignedToId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.AssignedToId == filter.AssignedToId.Value);
        }

        if (!string.IsNullOrEmpty(filter.AssignedToFirstName))
        {
            predicate = predicate.And(e => e.AssignedTo.FirstName.Contains(filter.AssignedToFirstName));
        }

        if (!string.IsNullOrEmpty(filter.AssignedToSurname))
        {
            predicate = predicate.And(e => e.AssignedTo.Surname.Contains(filter.AssignedToSurname));
        }

        return predicate;
    }

    public async Task<IEnumerable<StockAuditItem>> GetStockAuditItemsByStockAuditId(Guid stockAuditId)
    {
        return await this.context.StockAuditItems.Include(c=> c.Product).AsNoTracking().Where(c => c.StockAuditId == stockAuditId).ToListAsync();
    }

    public async Task<bool> UpdateStockAudit(StockAudit model)
    {
        model.Modified = DateTimeOffset.Now;
        model.StockAuditStatusId = (int)StockAuditStatusEnum.Saved;
        var instance = await this.context.StockAudits.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            model.Adapt(instance);

            if (model.StockAuditTypeId == (int)StockAuditTypeEnum.RetailerAudit)
            {
                if (model.WarehouseId == null)
                {
                    var warehouseType = await context.WarehouseTypes.FirstOrDefaultAsync(x => x.Code == "RET");

                    var retailer = await context.RetailerProfiles.FirstOrDefaultAsync(x => x.RetailerId == model.RetailerId);
                    var warehouse = await context.Warehouses.FirstOrDefaultAsync(c => c.CompanyId == retailer.CompanyId
                    && c.WarehouseTypeId == warehouseType.Id);

                    if (warehouse != null)
                        model.WarehouseId = warehouse.Id;
                }
            }

            if (await this.context.SaveChangesAsync() > 0)
            {
                var statusChange = new StockAuditStatusChange
                {
                    StockAuditId = model.Id,
                    StockAuditStatusId = model.StockAuditStatusId,
                    Created = model.Created,
                    CreatedBy = model.CreatedBy,
                    AssignedToId = model.AssignedToId
                };

                _ = await _stockAuditStatusChangeRepository.InsertAsync(statusChange);


                return true;
            }
            else
            {
                return false;
            }
                               
        }

        throw new InvalidDataException("No matching record for specified Id, update failed!");
    }

    public async Task<BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse> CompleteStockAudit(CompleteStockAuditRequest request)
    {
        try
        {
            var stockAudit = await this.context.StockAudits.FirstOrDefaultAsync(m => m.Id == request.StockAuditId);
            stockAudit.StockAuditStatusId = (int)StockAuditStatusEnum.Completed;
            stockAudit.Modified = DateTimeOffset.Now;
            stockAudit.ModifiedBy = request.CurrentUserId;

            if (await this.context.SaveChangesAsync() > 0)
            {
                var statusChange = new StockAuditStatusChange
                {
                    StockAuditId = stockAudit.Id,
                    StockAuditStatusId = stockAudit.StockAuditStatusId,
                    Created = DateTimeOffset.Now,
                    CreatedBy = request.CurrentUserId,
                    AssignedToId = stockAudit.AssignedToId,
                    Note = request.Note,
                    GPSCoOrdinates = request.GPSCoOrdinates
                };

                _ = await _stockAuditStatusChangeRepository.InsertAsync(statusChange);

                return new BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse { ResultId = 1, Code = "SUCC", Description = "Completed Stock Audit" };
            }
            else
            {
               return new BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse { ResultId = 0, Code = "ERROR", Description = "No response from stored procedure." };
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<StockAudit> GetStockAuditById(Guid id)
    {
        return await this.context.StockAudits.AsNoTracking().Include(c => c.StockAuditStatus)
                        .Include(c => c.StockAuditType)
                        .Include(c => c.AssignedTo)
                        .Include(c => c.CRMTeam)
                        .Include(c => c.Warehouse)
                        .Include(c => c.StockAuditStatusChanges).ThenInclude( c=> c.AssignedTo)
                        .Include(c => c.StockAuditStatusChanges).ThenInclude(c => c.StockAuditStatus)
                        .Include(c => c.StockAuditItems).ThenInclude(c => c.Product).Where(c => c.Id == id).FirstOrDefaultAsync();
    }

    public async Task<StockAuditItem> CreateStockAuditItem(StockAuditItem model)
    {

        if(await this.StockAuditItemAlreadyExists(model))
            throw new InvalidDataException("Stock Audit Item already exists, insert failed!");

        model.Id = Guid.NewGuid();
        model.Created = DateTimeOffset.Now;

        var instance = await this.context.StockAuditItems.FirstOrDefaultAsync(m => m.Id == model.Id);
        if (instance == null)
        {
            this.context.StockAuditItems.Add(model);
            await this.context.SaveChangesAsync();
            
            return model;
        }

        throw new InvalidDataException("An existing record match was found, insert failed!");
    }

    public async Task<bool> UpdateStockAuditItem(StockAuditItem model)
    {

        if (await this.OnUpdateStockAuditItemAlreadyExists(model))
            throw new InvalidDataException("Stock Audit Item already exists, update failed!");

        model.Modified = DateTimeOffset.Now;
        var instance = await this.context.StockAuditItems.SingleOrDefaultAsync(m => m.Id == model.Id);
        if (instance != null)
        {
            model.Adapt(instance);
            return await this.context.SaveChangesAsync() > 0;
        }

        throw new InvalidDataException("No matching record for specified Id, update failed!");
    }

    public async Task<StockAuditItem> GetStockAuditItemById(Guid id)
    {
        return await this.context.StockAuditItems.Include(c => c.Product).AsNoTracking().Where(c => c.Id == id).FirstOrDefaultAsync();
    }

    public async Task<bool> StockAuditItemAlreadyExists(StockAuditItem model)
    {
        bool exists = false;

        var product = await this.context.Products.AsNoTracking().FirstOrDefaultAsync(c => c.Id == model.ProductId);

        if (product.IsAsset)
        {
            if (model.SerialNumber != null)
            {
                var instance = await this.context.StockAuditItems.FirstOrDefaultAsync(m => m.StockAuditId == model.StockAuditId && m.ProductId == model.ProductId && m.SerialNumber == model.SerialNumber);
                if (instance != null)
                {
                    exists = true;
                }
            }
        }
        else
        {
            var instance = await this.context.StockAuditItems.FirstOrDefaultAsync(m => m.StockAuditId == model.StockAuditId && m.ProductId == model.ProductId);
            if (instance != null)
            {
                exists = true;
            }
        }    
        return exists;
    }

    public async Task<bool> OnUpdateStockAuditItemAlreadyExists(StockAuditItem model)
    {
        bool exists = false;

        var product = await this.context.Products.AsNoTracking().FirstOrDefaultAsync(c => c.Id == model.ProductId);

        if (product.IsAsset)
        {
            if (model.SerialNumber != null)
            {
                var instance = await this.context.StockAuditItems.FirstOrDefaultAsync(m => m.StockAuditId == model.StockAuditId && m.ProductId == model.ProductId && m.SerialNumber == model.SerialNumber);

                if (instance != null)
                {
                    if (instance.Id != model.Id)
                    {
                        exists = true;
                    }
                }
            }
        }
        else
        {
            exists = false;
        }
        return exists;
    }

    public async Task<bool> DeleteStockAuditItem(Guid id)
    {
        var instance = await this.context.StockAuditItems.Include(c=> c.StockAudit).SingleOrDefaultAsync(m => m.Id == id);
        if (instance != null)
        {
            if (instance.StockAudit.StockAuditStatusId != (int)StockAuditStatusEnum.Completed)
            {
                this.context.StockAuditItems.Remove(instance);

                return await this.context.SaveChangesAsync() > 0;
            }
            else
            {
                throw new InvalidDataException("Stock Audit has already been Completed, delete failed!");
            }
        }

        throw new InvalidDataException("No matching record for specified Id, delete failed!");
    }
}