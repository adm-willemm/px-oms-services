namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetTemplateNameByIdQuery(int Id) : IRequest<OMSResponse>;
