
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Filters;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Enums;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Storage;
using OMS.WMS.Company.Service.Core.Interfaces;
using System.Data;
using Microsoft.Data.SqlClient;

namespace OMS.WMS.Workflow.Domain.Services;

using Entities = BuildingBlocks.Domain.Entities;

public class CompanyWorkflowService : ICompanyWorkflowService
{
    private readonly Data.OMSWMSDbContext _context;

    private readonly IRepositoryService<CompanyWorkflow> _companyWorkflowRepository;
    private readonly IRepositoryService<CompanyAudit> _companyAuditRepository;
    private ICompanyDeltaService _companyDeltaService;
    public CompanyWorkflowService(Data.OMSWMSDbContext ctxt, IRepositoryService<CompanyWorkflow> companyWorkflowRepository, IRepositoryService<CompanyAudit> companyAuditRepository,
        ICompanyDeltaService companyDeltaService)
    {
        _context = ctxt;
        _companyWorkflowRepository = companyWorkflowRepository;
        _companyAuditRepository = companyAuditRepository;
        _companyDeltaService = companyDeltaService;
    }

    public async Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions()
    {
        return await _context.CompanyWorkflowActions.Where(e => e.IsActive).ToListAsync();
    }
    public async Task<List<Entities.CompanyWorkflowAction>> GetWorkflowActions(Guid cid)
    {
        var company = await _context.Companies.Where(c => c.Id == cid).FirstOrDefaultAsync();

        if (company.ContextId == 4)
        {
            return await (from c in _context.Companies
                          join cwf in _context.CompanyWorkflows on c.CompanyStatusId equals cwf.FromStatusId
                          join cwfa in _context.CompanyWorkflowActions on cwf.CompanyWorkflowActionId equals cwfa.Id
                          where cwf.ProcessTypeCode == "SALES-LEAD" &&
                                c.Id == cid && !c.IsDeleted.Value &&
                                cwf.IsActive && cwfa.IsActive
                          select cwfa
                         ).ToListAsync();
        }
        else
        {
            return await (from c in _context.Companies
                          join cwf in _context.CompanyWorkflows on c.CompanyStatusId equals cwf.FromStatusId
                          join cwfa in _context.CompanyWorkflowActions on cwf.CompanyWorkflowActionId equals cwfa.Id
                          where cwf.ProcessTypeCode == "COMP-VETTING" &&
                                c.Id == cid && !c.IsDeleted.Value &&
                                cwf.IsActive && cwfa.IsActive
                          select cwfa
                         ).ToListAsync();
        }
    }
    public async Task<BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse> ProcessWorkflow(Models.Commands.ProcessCompanyWorkflowCommand cmd, CancellationToken token = default)
    {
        if (cmd.request.EntityReferenceId == null)
        {
            var companyAudit = _context.CompanyAudits.Where(t1 =>
    !_context.CompanyAudits.Any(t2 => t1.Id == t2.Id && t2.VersionId > t1.VersionId) && t1.Id == cmd.request.ContextId).FirstOrDefaultAsync();

            cmd.request.EntityReferenceId = cmd.request.ContextId.ToString();
            cmd.request.EntityCode = CompanyApprovalEntityConstants.Company;
            cmd.request.EntityVersionId = companyAudit?.Result?.VersionId ?? 1;
        }

        var model = System.Text.Json.JsonSerializer.Serialize(cmd.request.Adapt<Models.Requests.ProcessWorkflowItemJson>());
        try
        {

            var result = (cmd.request.EntityCode == null)? (await _context.ProcessWorkflowProcedureResult
                                            .FromSqlInterpolated($"EXEC wrkflw.ProcessCompanyWorkflow @ProcessWorkflowModel={model}")
                                            .ToListAsync(token)).FirstOrDefault() : (await _context.ProcessWorkflowProcedureResult
                                            .FromSqlInterpolated($"EXEC wrkflw.ProcessCompanyEntityWorkflow @ProcessWorkflowModel={model}")
                                            .ToListAsync(token)).FirstOrDefault();

            if (result != null)
            {
                if (result.ResultId == 1)
                {
                    var wAction = await _context.CompanyWorkflowActions.Where(c => c.Code == "CNVRT").FirstOrDefaultAsync();
                    if (cmd.request.WorkflowActionId == wAction?.Id)
                    {
                       var convertResult = await this.ConvertSalesLeadToRetailer(cmd.request.ContextId);
                    }
                }
            }

            return result ?? new BuildingBlocks.Domain.Models.Response.ProcessWorkflowResponse { ResultId = 0, Code = "ERROR", Description = "No response from stored procedure." };
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<CompanyWorkflow> AddCompanyWorkflow(CompanyWorkflow model)
     => await _companyWorkflowRepository.InsertAsync(model);

    public async Task<bool> UpdateCompanyWorkflow(CompanyWorkflow model)
     => await _companyWorkflowRepository.UpdateAsync(model);

    public async Task<Entities.CompanyWorkflow> GetCompanyWorkflowById(Guid cid)
    {
        return await _context.CompanyWorkflows.AsNoTracking().Where(e => e.Id == cid).FirstOrDefaultAsync();
    }

    public async Task<PageData<CompanyWorkflow>> GetAllCompanyWorkFlows(PaginationModel pagination, GetCompanyWorkflowsFilter filter, CancellationToken token = default)
    {
        Expression<Func<CompanyWorkflow, bool>> query_filter = BuildFilterParams(filter);
        return await this._companyWorkflowRepository.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendCompanyWorkflowIncludes(),
                                pagination.SortBy, token);
    }

    private static Expression<Func<CompanyWorkflow, bool>> BuildFilterParams(GetCompanyWorkflowsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        Expression<Func<CompanyWorkflow, bool>> predicate = e => true;

        if (!string.IsNullOrEmpty(filter.Description))
        {
            predicate = predicate.And(e => e.Description.Contains(filter.Description));
        }

        if (filter.WorkflowId.HasValue && filter.WorkflowId.Value != null)
        {
            predicate = predicate.And(e => e.WorkflowId == filter.WorkflowId.Value);
        }

        if (filter.IsActive.HasValue && filter.IsActive.Value != null)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (!string.IsNullOrEmpty(filter.ProcessTypeCode))
        {
            predicate = predicate.And(e => e.ProcessTypeCode.Contains(filter.ProcessTypeCode));
        }

        if (filter.CompanyWorkflowActionId.HasValue && filter.CompanyWorkflowActionId.Value != null)
        {
            predicate = predicate.And(e => e.CompanyWorkflowActionId == filter.CompanyWorkflowActionId.Value);
        }

        if (filter.FromStatusId.HasValue && filter.FromStatusId.Value != null)
        {
            predicate = predicate.And(e => e.FromStatusId == filter.FromStatusId.Value);
        }

        if (filter.ToStatusId.HasValue && filter.ToStatusId.Value != null)
        {
            predicate = predicate.And(e => e.ToStatusId == filter.ToStatusId.Value);
        }

        if (filter.RequireApproval.HasValue && filter.RequireApproval.Value != null)
        {
            predicate = predicate.And(e => e.RequireApproval == filter.RequireApproval.Value);
        }

        if (filter.ContextId.HasValue && filter.ContextId.Value != null)
        {
            predicate = predicate.And(e => e.ContextId == filter.ContextId.Value);
        }



        return predicate;
    }

    public async Task<bool> ConvertSalesLeadToRetailer(Guid cid, CancellationToken token = default)
    {
        bool convert = false;
       
        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                var model = await _context.Companies.AsNoTracking().Where(c => c.Id == cid).FirstOrDefaultAsync();
                if (model == null)
                    throw new ArgumentNullException(nameof(model));

                model.CompanyStatusId = (int)CompanyStatusEnum.Converted;
                model.IsActive = false;
                model.ContextId = (int)CompanyContextIdFilter.Retailer;

                await _companyDeltaService.SaveDelta(new CompanyDeltaSynch()
                {
                    Created = DateTime.Now,
                    CompanyId = model.Id,
                    IsActive = true,
                    IsComplete = false,
                    CreatedBy = model.CreatedBy
                });

                int companyVersionId = 0;
                using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
                {
                    cmd.CommandText = "SELECT dbo.fn_NextCompanyVersionId(@companyId)";
                    cmd.Transaction = trans.GetDbTransaction();

                    SqlParameter param1 = new SqlParameter();
                    param1.ParameterName = "@companyId";
                    param1.SqlDbType = SqlDbType.UniqueIdentifier;
                    param1.Value = model.Id;

                    // pass parameter to the SQL Command
                    cmd.Parameters.Add(param1);
                    companyVersionId = (int)await cmd.ExecuteScalarAsync();
                }

                var companyAudit = model.Adapt<CompanyAudit>();
                companyAudit.HistoryId = Guid.NewGuid();
                companyAudit.VersionId = companyVersionId;



                _context.Companies.Update(model);

                // Add Initial Company Audit or History Record
                _context.CompanyAudits.Add(companyAudit);


                if (model.ContextId != null)
                {
                    var contextId = model?.ContextId ?? 0;
                    if (contextId == ((int)CompanyContextIdFilter.Retailer))
                    {
                        int retailerId = 0;
                        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
                        {
                            cmd.CommandText = "SELECT dbo.GetNextRetailerProfileStartId()";
                            cmd.Transaction = trans.GetDbTransaction();
                            retailerId = (int)await cmd.ExecuteScalarAsync();
                        }

                        //*****Add Default Company Context Retailer
                        var retailerProfile = new RetailerProfile()
                        {
                            CompanyId = model.Id,
                            RetailerStatusId = 1,
                            RetailerId = retailerId.ToString().PadLeft(6, '0'),
                            Code = "000",
                            OnlinePriv = "000",
                            DepositAmount = 0,

                            CommissionClassId = 1,
                            CashingTypeId = 2,
                            ITCRiskTypeId = 1,
                            IsActive = false,
                            Created = DateTimeOffset.Now,
                            CreatedBy = model.CreatedBy,
                            Modified = DateTimeOffset.Now,
                            ModifiedBy = model.ModifiedBy,
                            IsDeleted = false

                        };
                        await _context.RetailerProfiles.AddAsync(retailerProfile);

                        // Add Initial Retailer Profile Audit or History Record
                        var retailerProfileAudit = retailerProfile.Adapt<RetailerProfileAudit>();
                        retailerProfileAudit.HistoryId = Guid.NewGuid();
                        retailerProfileAudit.VersionId = 1;
                        _context.RetailerProfileAudits.Add(retailerProfileAudit);

                        //Add the default tellers
                        for (int i = 0; i <= 1; i++)
                        {
                            var retailerTeller = new RetailerTeller()
                            {
                                Id = Guid.NewGuid(),
                                CompanyId = model.Id,
                                Created = DateTime.Now,
                                CreatedBy = model.CreatedBy,
                                TemplateId = 3,
                                DefaultLangCode = "en",
                                FinancialClass = "3",
                                TellerSSTId = (int)TellerSSTEnum.Teller,
                                TellerTypeId = 3,
                                TellerNumber = retailerProfile.RetailerId + "0" + i.ToString()
                            };

                            //Check to enable only the first teller
                            if (i == 0)
                                retailerTeller.IsActive = true;
                            else
                                retailerTeller.IsActive = false;

                            await _context.RetailerTellers.AddAsync(retailerTeller);

                            // Add Initial Retailer Teller Audit or History Record
                            var retailerTellerAudit = retailerTeller.Adapt<RetailerTellerAudit>();
                            retailerTellerAudit.HistoryId = Guid.NewGuid();
                            retailerTellerAudit.VersionId = 1;
                            _context.RetailerTellerAudits.Add(retailerTellerAudit);

                        }

                        //Add the default terminals
                        for (int i = 0; i <= 1; i++)
                        {
                            var retailerTerminal = new RetailerTerminal()
                            {
                                Id = Guid.NewGuid(),
                                CompanyId = model.Id,
                                Created = DateTime.Now,
                                TemplateId = 2,
                                FinancialClassId = 4,
                                CommissionClassId = 1,
                                ActivationDate = DateTime.Now,
                                CreatedBy = model.CreatedBy,
                                IsActive = false,
                                RetailerTellerId = new Guid(),
                                TerminalNumber = retailerProfile.RetailerId + "0" + i.ToString(),
                                TerminalTypeId = 2
                            };

                            //Check to enable only the first terminal
                            if (i == 0)
                                retailerTerminal.IsActive = true;
                            else
                                retailerTerminal.IsActive = false;


                            await _context.RetailerTerminals.AddAsync(retailerTerminal);

                            // Add Initial Retailer Terminal Audit or History Record
                            var retailerTerminalAudit = retailerTerminal.Adapt<RetailerTerminalAudit>();
                            retailerTerminalAudit.HistoryId = Guid.NewGuid();
                            retailerTerminalAudit.VersionId = 1;
                            _context.RetailerTerminalAudits.Add(retailerTerminalAudit);
                        }

                        var warehouseType = await _context.WarehouseTypes.FirstOrDefaultAsync(x => x.Code == "RET");
                        _context.Warehouses.Add(new Warehouse()
                        {
                            Id = Guid.NewGuid(),
                            CompanyId = model.Id,
                            WarehouseTypeId = warehouseType.Id,
                            SageEvoTypeId = 1,
                            Code = retailerId.ToString(),
                            Description = model.CompanyName,
                            GPSLocation = "0.00,0.00",
                            CreatedBy = model.CreatedBy,
                            Created = DateTimeOffset.Now,
                            IsActive = model.IsActive.Value,
                            Modified = DateTimeOffset.Now,
                            ModifiedBy = model.ModifiedBy,
                            IsDeleted = model.IsDeleted.Value
                        });



                    }
                }

                _context.CompanyStatusChanges.Add(new CompanyStatusChange()
                {
                    CompanyId = model.Id,
                    CompanyStatusId = model.CompanyStatusId.Value,
                    CreatedBy = model.CreatedBy,
                    Created = DateTimeOffset.Now,
                    IsActive = model.IsActive.Value,
                    Modified = DateTimeOffset.Now,
                    ModifiedBy = model.ModifiedBy,
                    IsDeleted = model.IsDeleted.Value
                });

                var countOfSavedEntities = await _context.SaveChangesAsync();
                await trans.CommitAsync();
                convert = true;
                return convert;
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync();
                throw;
            }
        }
    }
}
