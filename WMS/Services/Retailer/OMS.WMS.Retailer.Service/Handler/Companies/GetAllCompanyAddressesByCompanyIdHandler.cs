using BuildingBlocks.Infrastructure.ExtensionsManager;
using Mapster;
using OMS.WMS.Retailer.Data.Responses.Companies;
using OMS.WMS.Retailer.Service.Query.Company;

namespace OMS.WMS.Retailer.Service.Handler.Company;

public class GetAllCompanyAddressesByCompanyIdHandler : IRequestHandler<GetAllCompanyAddressesByCompanyIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetAllCompanyAddressesByCompanyIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }  

    public async Task<OMSResponse> Handle(GetAllCompanyAddressesByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        var response = (await _companyService.GetCompanyAddressesByCompanyId(request.CompanyId)).ToList();
        var adaptedResponse = response.IsNotNullOrEmpty() ? response.Adapt<List<CompanyAddressesResponse>>() : null;
        return OMSResponse.CustomExistsResponse(adaptedResponse);
    }
}