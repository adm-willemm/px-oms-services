namespace OMS.WMS.Company.Service.Query.Company;

public record GetRetailerProfileAuditByIdAndVersionIdQuery(Guid Id, int VersionId) : IRequest<OMSResponse> { }