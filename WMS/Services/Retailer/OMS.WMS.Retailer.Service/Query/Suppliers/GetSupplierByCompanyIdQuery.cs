namespace OMS.WMS.Retailer.Service.Query.Suppliers;

public record GetSupplierByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse>;