namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCommissionClassByIdQuery(int Id) : IRequest<OMSResponse>;
