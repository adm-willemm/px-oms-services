using OMS.WMS.Company.Data.Requests.Suppliers;

namespace OMS.WMS.Company.Service.Command.Suppliers;

public record UpdateSupplierCommand(UpdateSupplierRequest UpdateSupplierRequest, Guid CompanyId) : IRequest<OMSResponse>;