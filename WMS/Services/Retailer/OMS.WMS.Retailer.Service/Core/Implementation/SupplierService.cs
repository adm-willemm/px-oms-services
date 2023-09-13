using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;

namespace OMS.WMS.Retailer.Service.Core.Implementation;

public class SupplierService : ISupplierService
{
    private readonly IRepositoryService<Supplier> _repositoryService;
    private readonly OMSWMSDbContext _context;
    public SupplierService(IRepositoryService<Supplier> repositoryService, OMSWMSDbContext context)
    {
        _repositoryService = repositoryService;
        _context = context;
    }

    public async Task<Supplier> CreateSupplier(Supplier supplier)
    {
       Supplier supplierDb = null;
       var result = await _repositoryService.InsertAsync(supplier);
        if (result.IsNull())
            return supplierDb;
        return result;
    }

    public async Task<Supplier> GetSupplierByCompanyId(Guid id)
    {
        Supplier supplierDb = null;
        var result = await _repositoryService.GetAsync(x => x.CompanyId == id);
        if (result.IsNull())
            return supplierDb;
        return result;
    }

    public async Task<IEnumerable<Supplier>> GetAllSuppliers(int page, int pageSize)
    {
        var response = _context.Suppliers.AsQueryable();      
        return await response.Skip((page - 1) * pageSize).Take(pageSize).ToArrayAsync();
    }

    public async Task<bool> UpdateSupplier(Supplier supplier)
        => await _repositoryService.UpdateAsync(supplier);
}