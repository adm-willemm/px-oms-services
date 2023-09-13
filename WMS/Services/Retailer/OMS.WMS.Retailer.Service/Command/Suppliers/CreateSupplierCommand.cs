using OMS.WMS.Retailer.Data.Requests.Suppliers;

namespace OMS.WMS.Retailer.Service.Command.Suppliers;

public record CreateSupplierCommand(CreateSupplierRequest CreateSupplierRequest, Guid CompanyId) : IRequest<OMSResponse>;