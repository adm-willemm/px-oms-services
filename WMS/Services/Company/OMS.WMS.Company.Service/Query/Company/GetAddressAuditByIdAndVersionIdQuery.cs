namespace OMS.WMS.Company.Service.Query.Company;

public record GetAddressAuditByIdAndVersionIdQuery(Guid Id, int VersionId) : IRequest<OMSResponse> { }