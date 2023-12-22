using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Entities;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using System.Linq.Expressions;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
//using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Enums;
using OMS.WMS.StockTicket.Service.Interface;
using System;


namespace OMS.WMS.StockTicket.Service.Implementation;

public class WorkFlowService : IWorkFlowService
{
    private readonly OMSWMSDbContext context;
    private readonly IRepositoryService<Workflow> _workFlowRepository;
    private readonly IRepositoryService<StockTicketType> _stockTicketTypeRepository;
    private readonly IRepositoryService<StockTicketStatusChange> _stockTicketStatusChangeRepository;
    private readonly IRepositoryService<StockTicketStatus> _stockTicketStatusRepository;
    private readonly IRepositoryService<StockTicketItem> _stockTicketItemRepository;
    private readonly IRepositoryService<StockTicketItemStatus> _stockTicketItemStatusRepository;
    public WorkFlowService(
                        OMSWMSDbContext ctxt,
                        IRepositoryService<Workflow> workFlowRepository,
                        IRepositoryService<StockTicketType> stockTicketTypeRepository,
                        IRepositoryService<StockTicketStatusChange> stockTicketStatusChangeRepository,
                        IRepositoryService<StockTicketStatus> stockTicketStatusRepository,
                        IRepositoryService<StockTicketItem> stockTicketItemRepository,
                        IRepositoryService<StockTicketItemStatus> stockTicketItemStatusRepository)
    {
        this.context = ctxt;
        this._workFlowRepository = workFlowRepository;
        _stockTicketTypeRepository = stockTicketTypeRepository;
        _stockTicketStatusChangeRepository = stockTicketStatusChangeRepository;
        _stockTicketStatusRepository = stockTicketStatusRepository;
        _stockTicketItemRepository = stockTicketItemRepository;
        _stockTicketItemStatusRepository = stockTicketItemStatusRepository;
    }
    
    public async Task<Workflow?> GetWorkFlowById(Guid id)
    {
        return await _workFlowRepository.GetByKeyAsync(filter: e => e.Id == id);
    }            

    public async Task<PageData<Workflow>> GetAllWorkFlows(PaginationModel pagination, GetStockTicketWorkflowsFilter filter, CancellationToken token = default)
    {
        Expression<Func<Workflow, bool>> query_filter = BuildFilterParams(filter);
        return await this._workFlowRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendWorkFlowIncludes(),
                                pagination.SortBy, token);
    }

    public async Task<bool> UpdateWorkFlow(Workflow workFlow)
    {
        if (workFlow == null)
            throw new ArgumentNullException(nameof(workFlow));

        var updatestatus = await _workFlowRepository.UpdateAsync(workFlow);

        await context.SaveChangesAsync();
        return updatestatus;
    }

    private static Expression<Func<BuildingBlocks.Domain.Entities.Workflow, bool>> BuildFilterParams(GetStockTicketWorkflowsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<BuildingBlocks.Domain.Entities.Workflow, bool>> predicate = e => true;

        if (filter.WorkflowId.HasValue && filter.WorkflowId.Value != null)
        {
            predicate = predicate.And(e => e.Id == filter.WorkflowId.Value);
        }       

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        return predicate;
    }

    public async Task<List<StockTicketType>> GetAllStockTicketTypes(CancellationToken token = default)
    {
        return await _stockTicketTypeRepository.GetAsync(filter: e => e.IsActive);
    }

    public async Task<IEnumerable<StockTicketStatus>> GetAllStockTicketStatusesAsync()
        => await _stockTicketStatusRepository.GetAsync(filter: e => e.IsActive);

    public async Task<BuildingBlocks.Domain.Entities.StockTicket> CreateStockTicket(BuildingBlocks.Domain.Entities.StockTicket stockTicket)
    {
        if (stockTicket == null)
            throw new ArgumentNullException(nameof(stockTicket));

        stockTicket.Id = Guid.NewGuid();
        stockTicket.IsActive = true;

        await context.StockTickets.AddAsync(stockTicket);
        await context.SaveChangesAsync();

        return stockTicket;
    }

    public async Task<bool> UpdateStockTicket(Workflow workFlow)
    {
        if (workFlow == null)
            throw new ArgumentNullException(nameof(workFlow));

        var updatestatus = await _workFlowRepository.UpdateAsync(workFlow);

        await context.SaveChangesAsync();
        return updatestatus;
    }

    public async Task<Workflow> CreateWorkFlow(Workflow workFlow)
    {
        if (workFlow == null)
            throw new ArgumentNullException(nameof(workFlow));

        workFlow.Id = Guid.NewGuid();
        workFlow.IsActive = true;

        await context.Workflows.AddAsync(workFlow);
        await context.SaveChangesAsync();

        return workFlow;
    }

    public async Task<IEnumerable<StockTicketItem>> GetAllStockTicketItems(Guid stockTicketId)
    => await _stockTicketItemRepository.GetAsync(filter: x => x.StockTicketId == stockTicketId);
    public async Task<StockTicketItem?> GetStockTicketItemById(Guid stockTicketItemId)
        => await _stockTicketItemRepository.GetByKeyAsync(filter: x => x.Id == stockTicketItemId);

    public async Task<IEnumerable<StockTicketItemStatus>> GetStockTicketItemStatuses()
    => await _stockTicketItemStatusRepository.GetAsync(filter: x => x.IsActive);

    
}
