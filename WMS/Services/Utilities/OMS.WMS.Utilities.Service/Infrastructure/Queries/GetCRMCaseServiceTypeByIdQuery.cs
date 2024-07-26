namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCRMCaseServiceTypeByIdQuery(int Id) : IRequest<OMSResponse>;
