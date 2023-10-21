using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Company.Service.Core.Implementation;

public class SupplierService : ISupplierService
{
    private readonly IRepositoryService<Supplier> _repositoryService;
    private readonly OMSWMSDbContext _context;
    public SupplierService(IRepositoryService<Supplier> repositoryService, OMSWMSDbContext context)
    {
        _repositoryService = repositoryService;
        _context = context;
    }

    public async Task<Supplier> CreateSupplier(Supplier model)
    {
       Supplier supplierDb = null;
       var result = await _repositoryService.InsertAsync(model);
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
        => await _repositoryService.UpdateAsync(model);
}