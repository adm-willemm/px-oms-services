using OMS.WMS.Retailer.Data;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Service.Handler.Companies;

public class GetCompanyByIdHandler : IRequestHandler<GetCompanyByIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetCompanyByIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _companyService.GetCompanyById(request.Id);
        return OMSResponse.CustomExistsResponse(response.ToCompanyResponse());
    }
}