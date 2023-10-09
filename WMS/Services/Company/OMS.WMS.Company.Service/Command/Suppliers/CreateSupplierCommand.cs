using OMS.WMS.Company.Data.Requests.Suppliers;

namespace OMS.WMS.Company.Service.Command.Suppliers;

public record CreateSupplierCommand(CreateSupplierRequest CreateSupplierRequest, Guid CompanyId) : IRequest<OMSResponse>;