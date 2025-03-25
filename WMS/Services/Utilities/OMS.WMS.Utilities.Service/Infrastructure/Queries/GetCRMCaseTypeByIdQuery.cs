namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCRMCaseTypeByIdQuery(int Id) : IRequest<OMSResponse>;
