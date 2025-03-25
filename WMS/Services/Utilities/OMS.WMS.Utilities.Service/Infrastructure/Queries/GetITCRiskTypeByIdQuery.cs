namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetITCRiskTypeByIdQuery(int Id) : IRequest<OMSResponse>;
