namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetWarehouseTypeByIdQuery(int Id) : IRequest<OMSResponse>;
