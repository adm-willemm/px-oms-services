namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetCRMCaseRequestTypeByIdQuery(int Id) : IRequest<OMSResponse>;
