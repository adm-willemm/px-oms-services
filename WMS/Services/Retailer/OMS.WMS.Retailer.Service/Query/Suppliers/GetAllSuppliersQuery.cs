namespace OMS.WMS.Retailer.Service.Query.Suppliers;

public record GetAllSuppliersQuery(int Page, int PageSize) : IRequest<OMSResponse>;