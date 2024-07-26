namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCRMCaseProblemTypeByIdQuery(int Id) : IRequest<OMSResponse>;
