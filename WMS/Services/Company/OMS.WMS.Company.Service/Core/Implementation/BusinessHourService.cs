using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Company.Data.Filters;
using OMS.WMS.Data;
using System.Linq.Expressions;
using static OMS.WMS.Company.Data.Filters.GetCompanyBankDetailsFilter;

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

    public async Task<CompanyBusinessHour> CreateCompanyBusinessHour(CompanyBusinessHour model)
     => await _companyBusinessHour.InsertAsync(model);

    public async Task<bool> UpdateCompanyBusinessHour(CompanyBusinessHour model)
     => await _companyBusinessHour.UpdateAsync(model);

    public async Task<CompanyBusinessHour> GetCompanyBusinessHourById(int id)
     => await _companyBusinessHour.GetSingleAsync(filter: x => x.Id == id, includeFunc: query => query.ExtendCompanyBusinessHoursIncludes());   

    public async Task<CompanyBusinessHour> GetCompanyBusinessHourByCompanyIdAndBusinessDayId(Guid companyId, int businessDayId)
    => await _companyBusinessHour.GetSingleAsync(filter: x => x.CompanyId == companyId && x.BusinessDayId == businessDayId, includeFunc: query => query.ExtendCompanyBusinessHoursIncludes());

    public async Task<IEnumerable<CompanyBusinessHour>> GetCompanyBusinessHoursByCompanyId(Guid companyId)
    => await _companyBusinessHour.GetAsync(filter: x => x.CompanyId == companyId, includeFunc: query => query.ExtendCompanyBusinessHoursIncludes());
}