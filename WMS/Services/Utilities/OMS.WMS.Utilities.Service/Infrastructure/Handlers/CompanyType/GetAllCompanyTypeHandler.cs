using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllCompanyTypeHandler : IRequestHandler<GetAllCompanyTypeQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllCompanyTypeHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllCompanyTypeQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllCompanyType();
        return OMSResponse.CustomExistsResponse(response.Adapt<List<CompanyTypeDto>>());
    }
}