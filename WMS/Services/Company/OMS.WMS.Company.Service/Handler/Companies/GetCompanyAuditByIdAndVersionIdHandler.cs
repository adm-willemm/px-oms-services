using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompanyAuditByIdAndVersionIdHandler : IRequestHandler<GetCompanyAuditByIdAndVersionIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetCompanyAuditByIdAndVersionIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetCompanyAuditByIdAndVersionIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _companyService.GetCompanyAuditByIdAndVersionId(query.Id, query.VersionId);
        return OMSResponse.CustomExistsResponse(data);
    }
}