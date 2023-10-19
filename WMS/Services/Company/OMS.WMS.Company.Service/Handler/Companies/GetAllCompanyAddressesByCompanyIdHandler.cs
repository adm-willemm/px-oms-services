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

    public async Task<OMSResponse> Handle(GetAllCompanyAddressesByCompanyIdQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetCompanyAddressesByCompanyId(query.CompanyId), "No Company Address record/s found!");
    }
}