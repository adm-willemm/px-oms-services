namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCRMCaseResolutionTypeByIdQuery(int Id) : IRequest<OMSResponse>;
