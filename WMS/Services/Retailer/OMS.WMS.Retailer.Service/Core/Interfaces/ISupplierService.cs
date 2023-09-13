using OMS.WMS.Retailer.Data.Requests.Suppliers;

namespace OMS.WMS.Retailer.Service.Core.Interfaces;

public interface ISupplierService
{
    Task<Supplier> CreateSupplier(Supplier supplier);
    Task<Supplier> GetSupplierByCompanyId(Guid id);
    Task<IEnumerable<Supplier>> GetAllSuppliers(int page, int pageSize);
    Task<bool> UpdateSupplier(Supplier supplier);
}