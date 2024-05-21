namespace OMS.WMS.Company.Service.Query.Company;

public record GetCompanyAuditByIdAndVersionIdQuery(Guid Id, int VersionId) : IRequest<OMSResponse> { }