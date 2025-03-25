using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Company.Data.Filters;
using OMS.WMS.Data;
using System.Data.Common;
using System.Data;
using System.Linq.Expressions;
using static OMS.WMS.Company.Data.Filters.GetCompanyBankDetailsFilter;
using Microsoft.Data.SqlClient;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class BusinessHourService : IBusinessHourService
{

    private readonly IRepositoryService<CompanyBusinessHour> _companyBusinessHour;
    private readonly OMSWMSDbContext _context;
    public BusinessHourService(IRepositoryService<CompanyBusinessHour> companyBusinessHour, OMSWMSDbContext dbContext)
    {
        _companyBusinessHour = companyBusinessHour;
        _context = dbContext;
    }

    public async Task<CompanyBusinessHour> CreateCompanyBusinessHour(CompanyBusinessHour model, CancellationToken token = default)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                await _context.CompanyBusinessHours.AddAsync(model);
                await _context.SaveChangesAsync();

                if (model.Id > 0)
                {
                    // Add Initial Company Business Hours Audit or History Record
                    var companyBusinessHoursAudit = model.Adapt<CompanyBusinessHoursAudit>();
                    companyBusinessHoursAudit.HistoryId = Guid.NewGuid();
                    companyBusinessHoursAudit.VersionId = 1;
                    companyBusinessHoursAudit.Created = DateTime.Now;
                    companyBusinessHoursAudit.Modified = DateTime.Now;
                    companyBusinessHoursAudit.IsDeleted = false;
                    _context.CompanyBusinessHoursAudits.Add(companyBusinessHoursAudit);

                    await _context.SaveChangesAsync();

                    await trans.CommitAsync(token);
                }
                else
                {
                    await trans.RollbackAsync(token);
                }
            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return model;
    }

    public async Task<bool> UpdateCompanyBusinessHour(CompanyBusinessHour model, CancellationToken token = default)
    {
        bool updated = false;
        if (model == null)
            throw new ArgumentNullException(nameof(model));

        int companyBusinessHoursVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextCompanyBusinessHoursAuditVersionId(@id)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@id";
            param1.SqlDbType = SqlDbType.Int;
            param1.Value = model.Id;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            companyBusinessHoursVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                _context.CompanyBusinessHours.Update(model);
                // Add Next Company Business Hours VersionId Audit or History Record                

                var companyBusinessHoursAudit = model.Adapt<CompanyBusinessHoursAudit>();
                companyBusinessHoursAudit.HistoryId = Guid.NewGuid();
                companyBusinessHoursAudit.VersionId = companyBusinessHoursVersionId;

                _context.CompanyBusinessHoursAudits.Add(companyBusinessHoursAudit);
                updated = await _context.SaveChangesAsync() > 0;

                await trans.CommitAsync(token);

            }
            catch (Exception)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync(token);
                throw;
            }
        }

        return updated;
    }

    public async Task<CompanyBusinessHour> GetCompanyBusinessHourById(int id)
     => await _companyBusinessHour.GetSingleAsync(filter: x => x.Id == id, includeFunc: query => query.ExtendCompanyBusinessHoursIncludes());   

    public async Task<CompanyBusinessHour> GetCompanyBusinessHourByCompanyIdAndBusinessDayId(Guid companyId, int businessDayId)
    => await _companyBusinessHour.GetSingleAsync(filter: x => x.CompanyId == companyId && x.BusinessDayId == businessDayId, includeFunc: query => query.ExtendCompanyBusinessHoursIncludes());

    public async Task<IEnumerable<CompanyBusinessHour>> GetCompanyBusinessHoursByCompanyId(Guid companyId)
    => await _companyBusinessHour.GetAsync(filter: x => x.CompanyId == companyId, includeFunc: query => query.ExtendCompanyBusinessHoursIncludes());
}