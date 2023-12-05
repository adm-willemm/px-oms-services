
namespace OMS.WMS.Company.Service.Core.Interfaces;

public interface ISupplierService
{
    Task<Supplier> CreateSupplier(Supplier model);
    Task<Supplier> GetSupplierByCompanyId(Guid id);
    Task<IEnumerable<Supplier>> GetAllSuppliers(int page, int pageSize);
    Task<bool> UpdateSupplier(Supplier model);
}