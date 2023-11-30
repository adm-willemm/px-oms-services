namespace OMS.WMS.Company.Service.Query.General;

public record GetProvincesQuery(int Page, int PageSize) : IRequest<OMSResponse>;