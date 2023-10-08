namespace OMS.WMS.Company.Service.Query.Suppliers;

public record GetAllSuppliersQuery(int Page, int PageSize) : IRequest<OMSResponse>;