
using BuildingBlocks.Domain.Models;
using static OMS.WMS.Company.Data.Filters.GetCompanyBankDetailsFilter;

namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface IBusinessHourService
{
    Task<CompanyBusinessHour> CreateCompanyBusinessHour(CompanyBusinessHour model, CancellationToken token = default);

    Task<bool> UpdateCompanyBusinessHour(CompanyBusinessHour model, CancellationToken token = default);

    Task<CompanyBusinessHour> GetCompanyBusinessHourById(int id);
    Task<CompanyBusinessHour> GetCompanyBusinessHourByCompanyIdAndBusinessDayId(Guid companyId, int businessDayId);

    Task<IEnumerable<CompanyBusinessHour>> GetCompanyBusinessHoursByCompanyId(Guid companyId);
}