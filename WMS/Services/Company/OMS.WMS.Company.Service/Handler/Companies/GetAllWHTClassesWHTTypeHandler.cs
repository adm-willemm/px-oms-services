using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Company;
using OMS.WMS.Company.Service.Query.Retailer;

namespace OMS.WMS.Company.Service.Handler.Retailers;

public class GetAllWHTClassesWHTTypeHandler : IRequestHandler<GetAllWHTClassesWHTTypeQuery, OMSResponse>
{
    private readonly ICompanyService _companyService;

    public GetAllWHTClassesWHTTypeHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }    

    public async Task<OMSResponse> Handle(GetAllWHTClassesWHTTypeQuery request, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(await _companyService.GetAllWHTClassWHTType(), "WHT Class WHT Type record/s found!");
    }
}
