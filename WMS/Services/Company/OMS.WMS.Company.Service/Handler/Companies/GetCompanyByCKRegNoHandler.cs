using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompanyByCKRegNoHandler : IRequestHandler<GetCompanyByCKRegNoQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetCompanyByCKRegNoHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(GetCompanyByCKRegNoQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetCompanyByCKRegNo(query.CKRegNo), "No Company record/s found!");
    }
}