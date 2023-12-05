namespace OMS.WMS.Company.Service.Query.General;

public record GetRegionsQuery(int Page, int PageSize) : IRequest<OMSResponse>;