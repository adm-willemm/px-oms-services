namespace OMS.WMS.Company.Service.Query.General;

public record GetRegionByIdQuery(Guid regionId) : IRequest<OMSResponse>;