using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetAllCompanyContactsHandler : IRequestHandler<GetAllCompanyContactsQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public GetAllCompanyContactsHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    public async Task<OMSResponse> Handle(GetAllCompanyContactsQuery request, CancellationToken cancellationToken)
    {
        var result = await _companyService.GetAllCompanyContacts(request.CompanyId);
        if (result?.Count() < 1)
            return OMSResponse.CustomExistsResponse(result, CustomResponseMessages.NotFound("Company Contacts"));
        return OMSResponse.SuccessResponse(JsonConverterExtension.ReformedJson(result).Adapt<List<CompanyContactPersonDto>>());
    }
}
