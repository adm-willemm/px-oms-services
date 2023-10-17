using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompanyByIdHandler : IRequestHandler<GetCompanyByIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetCompanyByIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyById(request.Id);
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyDto>());
    }
}