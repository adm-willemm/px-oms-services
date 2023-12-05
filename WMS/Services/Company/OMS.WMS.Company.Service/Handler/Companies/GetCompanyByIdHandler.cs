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
        var data = await _companyService.GetCompanyById(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}