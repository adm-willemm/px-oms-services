using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetCompanyByRegistrationIdHandler : IRequestHandler<GetCompanyByRegistrationIdQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetCompanyByRegistrationIdHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(GetCompanyByRegistrationIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetCompanyByRegistrationId(request.RegistrationId);
            return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(result).Adapt<CompanyDto>());
    }
}