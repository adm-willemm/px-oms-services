
namespace OMS.WMS.Company.Service.Core.Interfaces;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using OMS.WMS.Company.Data.Filters;

public interface ICompanyDeltaService
{    
    Task<CompanyDeltaSynch> SaveDelta(CompanyDeltaSynch delta);
    Task<CompanyDeltaSynch> GetCompanyDelta(Guid companyId);
    //Task<CompanyDeltaSynch> SaveDeltaDetail(Guid? companyId, Guid? modifiedBy, DateTime modifiedDate);
}