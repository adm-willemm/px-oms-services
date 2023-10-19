using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Company;

public class GetAllCompanyAddressesByCompanyIdHandler : IRequestHandler<GetAllCompanyAddressesByCompanyIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetAllCompanyAddressesByCompanyIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetAllCompanyAddressesByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyAddressesByCompanyId(request.CompanyId);
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<List<CompanyAddressDto>>());
    }
}