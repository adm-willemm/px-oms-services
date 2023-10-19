using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompanyByIdHandler : IRequestHandler<GetCompanyByIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetCompanyByIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetCompanyByIdQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetCompanyById(query.Id), "No Company record/s found!");
    }
}