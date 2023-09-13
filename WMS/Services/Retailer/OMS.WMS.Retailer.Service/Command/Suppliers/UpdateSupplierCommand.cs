using OMS.WMS.Retailer.Data.Requests.Suppliers;

namespace OMS.WMS.Retailer.Service.Command.Suppliers;

public record UpdateSupplierCommand(UpdateSupplierRequest UpdateSupplierRequest, Guid CompanyId) : IRequest<OMSResponse>;