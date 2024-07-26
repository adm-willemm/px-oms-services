namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetStoreTypeByIdQuery(int Id) : IRequest<OMSResponse>;
