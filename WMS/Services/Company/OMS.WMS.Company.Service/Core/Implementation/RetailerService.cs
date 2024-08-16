using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OMS.WMS.Company.Data.Filters;
using BuildingBlocks.Domain.Entities;
using System.Linq.Expressions;
using BuildingBlocks.Infrastructure.Extensions;
using OMS.WMS.Company.Data.Responses.Retailers;
using System.Linq;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class RetailerService : IRetailerService
{
    private readonly IRepositoryService<RetailerProfile> _repository;
    private readonly IRepositoryService<RetailerTeller> _repositoryTeller;
    private readonly IRepositoryService<RetailerTerminal> _repositoryTerminal;
    private readonly IRepositoryService<RetailerStatus> _repositoryStatus;
    private readonly IRepositoryService<ITCRiskType> _itcRepository;
    private readonly IRepositoryService<CashingType> _repositoryCashingType;
    private readonly IRepositoryService<OnlineType> _repositoryOnlineType;    
    private readonly OMSWMSDbContext _context;
    private ICompanyDeltaService _companyDeltaService;
    private readonly IRepositoryService<RetailerProfileAudit> _repositoryAuditService;
    public RetailerService(
                IRepositoryService<RetailerProfile> repository, 
                IRepositoryService<RetailerTeller> repositoryTeller, 
                IRepositoryService<RetailerTerminal> repositoryTerminal, 
                OMSWMSDbContext context,
                IRepositoryService<RetailerStatus> repositoryStatus, 
                IRepositoryService<ITCRiskType> repositoryITC, 
                IRepositoryService<OnlineType> respositoryOnlineType, 
                IRepositoryService<CashingType> repositoryCashingType, 
                ICompanyDeltaService companyDeltaService,
                IRepositoryService<RetailerProfileAudit> repositoryAuditService)
    {
        _context = context;
        _repository = repository;
        _repositoryTeller = repositoryTeller;
        _repositoryTerminal = repositoryTerminal;
        _repositoryStatus = repositoryStatus;
        _itcRepository = repositoryITC;
        _repositoryOnlineType = respositoryOnlineType;
        _repositoryCashingType = repositoryCashingType;        
        _companyDeltaService = companyDeltaService;
        _repositoryAuditService = repositoryAuditService;
    }

    public async Task<PageData<RetailerProfile>> GetAllRetailerProfiles(int page, int pageSize, GetRetailerProfileFilter filter)
    {
        var response = _context.RetailerProfiles.AsQueryable();

        if (filter.IsNotNull())
        {
            if (!string.IsNullOrEmpty(filter.RetailerId))
                response = response.Where(e => e.RetailerId == filter.RetailerId);

            if (filter.RetailerTypeId > 0)
                response = response.Where(e => e.RetailerTypeId == filter.RetailerTypeId);
            
            if (filter.Status.HasValue)
                response = response.Where(e => e.IsActive == filter.Status);
        }

        var itemCount = await response.CountAsync();

        response = response.Include(e => e.RetailerType).Include(e => e.StoreTypeNavigation).Include(e => e.FinancialClass).Include(e => e.Company);
        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PageData<RetailerProfile> { TotalCount = result.Count, EntityData = result };        
    }

    public async Task<PageData<RetailerTeller>> GetRetailerTellersByCompanyId(Guid retailerId, int page, int pageSize)
    {
        var response = _context.RetailerTellers.AsQueryable();
        response = response.Where(x => x.CompanyId == retailerId);

        var itemCount = await response.CountAsync();
       
        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PageData<RetailerTeller> { TotalCount = itemCount, EntityData = result };
    }

    public async Task<RetailerProfile> GetRetailerProfileByRetailerId(string retailerId)
        => await _repository.GetSingleAsync(filter: x => x.RetailerId == retailerId);

    public async Task<RetailerProfile> GetRetailerProfileById(Guid id)
        => await _repository.GetSingleAsync(filter: x => x.CompanyId == id, includeFunc: query => query.Include(x => x.Company).Include(x => x.ITCRiskType).Include(x => x.OnlineType));

    public async Task<RetailerTeller> GetRetailerTellerByTellerNumber(string tellerNumber)
        => await _repositoryTeller.GetSingleAsync(filter: x => x.TellerNumber == tellerNumber);

    public async Task<RetailerTerminal> GetRetailerTerminalByTerminalNumber(string terminalNumber)
        => await _repositoryTerminal.GetSingleAsync(filter: x => x.TerminalNumber == terminalNumber);

    public async Task<RetailerTerminal> GetRetailerTerminalById(Guid terminalId)
        => await _repositoryTerminal.GetSingleAsync(filter: x => x.Id == terminalId, includeFunc: query => query.Include(x => x.Company).Include(x => x.TerminalType));

    public async Task<RetailerProfile> CreateRetailerProfile(RetailerProfile model)
    {
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });
        return await _repository.InsertAsync(model);
    }
        
    public async Task<RetailerTeller> CreateRetailerTeller(RetailerTeller model)
    {               
        //model.TellerNumber = _context.RetailerTellers.Select(u => OMSWMSDbContext.fn_GetNextTellerNumber(model.TellerNumber)).FirstOrDefault();         
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });

        //Add Initial Audit Record
        var retailerTellerAudit = model.Adapt<RetailerTellerAudit>();
        retailerTellerAudit.HistoryId = Guid.NewGuid();
        retailerTellerAudit.VersionId = 1;
        _context.RetailerTellerAudits.Add(retailerTellerAudit);


        return await _repositoryTeller.InsertAsync(model);
    }        

    public async Task<RetailerTeller> GetRetailerTellerById(Guid id, Guid retailerId)
        => await _repositoryTeller.GetSingleAsync(filter: x => x.Id == id && x.CompanyId == retailerId);

    public async Task<bool> UpdateRetailerTeller(RetailerTeller model)
    {
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });

        int tellerVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextRetailerTellerAuditVersionId(@id)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@id";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = model.Id;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            tellerVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var retailerTellerAudit = model.Adapt<RetailerTellerAudit>();
        retailerTellerAudit.HistoryId = Guid.NewGuid();
        retailerTellerAudit.VersionId = tellerVersionId;
        _context.RetailerTellerAudits.Add(retailerTellerAudit);


        return await _repositoryTeller.UpdateAsync(model);
    }        

    public async Task<bool> UpdateRetailerTerminal(RetailerTerminal model)
    {
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });

        int terminalVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextRetailerTerminalAuditVersionId(@id)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@id";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = model.Id;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            terminalVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var retailerTerminalAudit = model.Adapt<RetailerTerminalAudit>();
        retailerTerminalAudit.HistoryId = Guid.NewGuid();
        retailerTerminalAudit.VersionId = terminalVersionId;
        _context.RetailerTerminalAudits.Add(retailerTerminalAudit);

        return await _repositoryTerminal.UpdateAsync(model);
    }        

    public async Task<RetailerTerminal> CreateRetailerTerminal(RetailerTerminal model)
    {
        //Add the functionality to add the Terminal number
        //model.TerminalNumber = _context.RetailerTellers.Select(u => OMSWMSDbContext.fn_GetNextTerminalNumber(model.TerminalNumber)).FirstOrDefault(); 
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTime.Now });

        //Add Initial Audit Record
        var retailerTerminalAudit = model.Adapt<RetailerTerminalAudit>();
        retailerTerminalAudit.HistoryId = Guid.NewGuid();
        retailerTerminalAudit.VersionId = 1;
        _context.RetailerTerminalAudits.Add(retailerTerminalAudit);

        return await _repositoryTerminal.InsertAsync(model);
    }        

    public async Task<IEnumerable<ITCRiskType>> GetITCRiskTypes()
        => await _itcRepository.GetAsync(filter: e => e.IsActive);

    public async Task<IEnumerable<CashingType>> GetCashingTypes()
        => await _repositoryCashingType.GetAsync(filter: e => e.IsActive);

    public async Task<IEnumerable<OnlineType>> GetOnlineTypes()
        => await _repositoryOnlineType.GetAsync(filter: e => e.IsActive);

    public async Task<PageData<RetailerTerminal>> GetRetailerTerminalsByCompanyId(Guid companyId, int page, int pageSize)
    {
        var response = _context.RetailerTerminals.AsQueryable();
        response = response.Where(x => x.CompanyId == companyId);
        var itemCount = await response.CountAsync();

        var result = await response.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PageData<RetailerTerminal> { TotalCount = itemCount, EntityData = result };
    }
    public async Task<RetailerTerminal> GetRetailerTerminalByRetailerTellerId(Guid tellerId)
    {
        RetailerTerminal retailerTerminal = null;
        var terminal = await _repositoryTerminal.GetSingleAsync(filter: x => x.RetailerTellerId == tellerId);
        if (terminal.IsNull())
            return retailerTerminal;
        return terminal;
    }
    public async Task<RetailerTerminal> GetRetailerTerminalByRetailerId(Guid tellerId, Guid retailerId)
    {
        RetailerTerminal retailerTerminal = null;
        var terminal = await _repositoryTerminal.GetSingleAsync(filter: x => x.RetailerTellerId == tellerId && x.CompanyId == retailerId);
        if (terminal.IsNull())
            return retailerTerminal;
        return terminal;
    }

    public async Task<PageData<RetailerTerminal>> GetAllRetailerTerminals(PaginationModel pagination, Data.Filters.GetRetailerTerminalsFilter filter, CancellationToken token = default)
    {
        Expression<Func<RetailerTerminal, bool>> query_filter = BuildFilterParams(filter);
        return await _repositoryTerminal.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendRetailerTerminalIncludes(),
                                ((pagination.SortBy != string.Empty) ? pagination.SortBy : "TerminalNumber"), token);
    }
    private static Expression<Func<RetailerTerminal, bool>> BuildFilterParams(GetRetailerTerminalsFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<RetailerTerminal, bool>> predicate = e => true;

        if (filter.ReferenceId.HasValue && filter.ReferenceId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.ReferenceId.Value);
        }

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.CompanyId == filter.CompanyId.Value);
        }


        if (filter.TemplateId.HasValue && filter.TemplateId.Value != 0)
        {
            predicate = predicate.And(e => e.TemplateId == filter.TemplateId.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>
                e.TerminalNumber.Contains(filter.TryMatch));
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (filter.IsDeleted.HasValue)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }

        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.Company.Company.CompanyName.Contains(filter.CompanyName));
        }

        if (!string.IsNullOrEmpty(filter.TerminalNumber))
        {
            predicate = predicate.And(e => e.TerminalNumber.Contains(filter.TerminalNumber));
        }       

        if (filter.TemplateId.HasValue && filter.TemplateId.Value > 0)
        {
            predicate = predicate.And(e => e.TemplateId == filter.TemplateId.Value);
        }

        if (filter.FinancialClassId.HasValue && filter.FinancialClassId.Value > 0)
        {
            predicate = predicate.And(e => e.FinancialClassId == filter.FinancialClassId.Value);
        }

        if (filter.CommissionClassId.HasValue && filter.CommissionClassId.Value > 0)
        {
            predicate = predicate.And(e => e.CommissionClassId == filter.CommissionClassId.Value);
        }

        if (filter.TerminalTypeId.HasValue && filter.TerminalTypeId.Value > 0)
        {
            predicate = predicate.And(e => e.TerminalTypeId == filter.TerminalTypeId.Value);
        }

        if (filter.ActivationDate != null)
        {
            var dayAddOffset = filter.ActivationDate.Value.AddDays(1);
            predicate = predicate.And(e => e.ActivationDate >= filter.ActivationDate & e.ActivationDate < dayAddOffset);
        }

        return predicate;
    }

    public async Task<PageData<RetailerTeller>> GetAllRetailerTellers(PaginationModel pagination, Data.Filters.GetRetailerTellersFilter filter, CancellationToken token = default)
    {
        Expression<Func<RetailerTeller, bool>> query_filter = BuildFilterParams(filter);
        return await _repositoryTeller.GetPagedAsync(
                                pagination, query_filter,
                                query => query.ExtendRetaileTellerIncludes(),
                                ((pagination.SortBy != string.Empty)? pagination.SortBy : "TellerNumber"), token);
    }
    private static Expression<Func<RetailerTeller, bool>> BuildFilterParams(GetRetailerTellersFilter filter)
    {
        if (filter == null || !filter.MustApplyFilter())
            return null;

        //if (filter == null)
        //    return null;

        Expression<Func<RetailerTeller, bool>> predicate = e => true;

        if (filter.ReferenceId.HasValue && filter.ReferenceId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.Id == filter.ReferenceId.Value);
        }

        if (filter.CompanyId.HasValue && filter.CompanyId.Value != Guid.Empty)
        {
            predicate = predicate.And(e => e.CompanyId == filter.CompanyId.Value);
        }

        if (filter.TemplateId.HasValue && filter.TemplateId.Value != 0)
        {
            predicate = predicate.And(e => e.TemplateId == filter.TemplateId.Value);
        }

        if (!string.IsNullOrEmpty(filter.TryMatch))
        {
            predicate = predicate.And(e =>

                e.TellerNumber.Contains(filter.TryMatch));
        }

        if (filter.IsActive.HasValue)
        {
            predicate = predicate.And(e => e.IsActive == filter.IsActive.Value);
        }

        if (filter.IsDeleted.HasValue)
        {
            predicate = predicate.And(e => e.IsDeleted == filter.IsDeleted.Value);
        }

        if (!string.IsNullOrEmpty(filter.CompanyName))
        {
            predicate = predicate.And(e => e.Company.Company.CompanyName.Contains(filter.CompanyName));
        }

        if (!string.IsNullOrEmpty(filter.TellerNumber))
        {
            predicate = predicate.And(e => e.TellerNumber.Contains(filter.TellerNumber));
        }

        if (filter.TellerTypeId.HasValue && filter.TellerTypeId.Value > 0)
        {
            predicate = predicate.And(e => e.TellerTypeId == filter.TellerTypeId.Value);
        }

        if (filter.TemplateId.HasValue && filter.TellerTypeId.Value > 0)
        {
            predicate = predicate.And(e => e.TellerTypeId == filter.TellerTypeId.Value);
        }        

        if (filter.FinancialClassId.HasValue && filter.FinancialClassId.Value > 0)
        {
            predicate = predicate.And(e => e.FinancialClass == filter.FinancialClassId.Value.ToString());
        }

        if (filter.TellerSSTId > 0)
        {
            predicate = predicate.And(e => e.TellerSSTId == filter.TellerSSTId);
        }

        if (!string.IsNullOrEmpty(filter.DefaultLangCode))
        {
            predicate = predicate.And(e => e.DefaultLangCode.Contains(filter.DefaultLangCode));
        }

        return predicate;
    }

    public async Task<bool> UpdateRetailerProfile(RetailerProfile model)
    {
        int retailerProfileVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextRPAuditVersionId(@companyId)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@companyId";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = model.CompanyId;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            retailerProfileVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var retailerProfileAudit = model.Adapt<RetailerProfileAudit>();
        retailerProfileAudit.HistoryId = Guid.NewGuid();
        retailerProfileAudit.VersionId = retailerProfileVersionId;

        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = model.ModifiedBy, Modified = DateTimeOffset.Now });

        _context.RetailerProfileAudits.Add(retailerProfileAudit);

        return await _repository.UpdateAsync(model);
    }        

    public async Task<IEnumerable<RetailerStatus>> GetRetailerProfileStatuses()
        => await _repositoryStatus.GetAsync(filter: x => x.IsActive);

    public async Task<RetailerTeller> GetRetailerTellerById(Guid id)
       => await _repositoryTeller.GetSingleAsync(filter: x => x.Id == id, includeFunc: query => query.ExtendRetaileTellerIncludes());

    public async Task<RetailerTerminalTellerCountResponse> GetRetailerTerminalTellerCountByCompanyId(Guid companyId)
    {
        var responseTerminals = _context.RetailerTerminals.Where(x => x.CompanyId == companyId).AsQueryable();
        var terminalCount = await responseTerminals.CountAsync();

        var responseTellers = _context.RetailerTellers.Where(x => x.CompanyId == companyId).AsQueryable();
        var tellerCount = await responseTellers.CountAsync();

        return new RetailerTerminalTellerCountResponse { TerminalCount = terminalCount, TellerCount = tellerCount };
    }

    public async Task<RetailerProfileAudit> GetRetailerProfileAuditByIdAndVersionId(Guid id, int versionId)
        => await _repositoryAuditService.GetByKeyAsync(filter: e => e.CompanyId == id && e.VersionId == versionId, includeFunc: query => query.ExtendRetailerProfileAuditIncludes());
}