using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class SupplierService : ISupplierService
{
    private readonly IRepositoryService<Supplier> _repositoryService;
    private ICompanyDeltaService _companyDeltaService;
    private readonly OMSWMSDbContext _context;
    public SupplierService(IRepositoryService<Supplier> repositoryService, OMSWMSDbContext context, ICompanyDeltaService companyDeltaService)
    {
        _repositoryService = repositoryService;
        _context = context;
        _companyDeltaService = companyDeltaService; 
    }

    public async Task<Supplier> CreateSupplier(Supplier model)
    {
       Supplier supplierDb = null;
       var result = await _repositoryService.InsertAsync(model);

        var companyDelta = await _companyDeltaService.GetCompanyDelta(model.CompanyId);

        if (companyDelta != null && companyDelta.IsComplete == false)
        {
            companyDelta.Modified = DateTime.Now;            
            await _companyDeltaService.SaveDelta(companyDelta);
        }

        if (result.IsNull())
            return supplierDb;
        return result;
    }

    public async Task<Supplier> GetSupplierByCompanyId(Guid id)
    {
        Supplier supplierDb = null;
        var result = await _repositoryService.GetSingleAsync(filter: x => x.CompanyId == id);
        if (result.IsNull())
            return supplierDb;
        return result;
    }

    public async Task<IEnumerable<Supplier>> GetAllSuppliers(int page, int pageSize)
    {
        var response = _context.Suppliers.AsQueryable();      
        return await response.Skip((page - 1) * pageSize).Take(pageSize).ToArrayAsync();
    }

    public async Task<bool> UpdateSupplier(Supplier model)
    {
        await _companyDeltaService.SaveDelta(new CompanyDeltaSynch() { CompanyId = model.CompanyId, ModifiedBy = Guid.Empty, Modified = DateTime.Now });
        return await _repositoryService.UpdateAsync(model);
    }        
}