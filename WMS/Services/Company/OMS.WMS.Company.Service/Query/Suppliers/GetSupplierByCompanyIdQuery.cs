namespace OMS.WMS.Company.Service.Query.Suppliers;

public record GetSupplierByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse>;