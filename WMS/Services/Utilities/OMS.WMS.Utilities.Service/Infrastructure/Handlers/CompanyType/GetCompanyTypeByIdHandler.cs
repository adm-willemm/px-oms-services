using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetCompanyTypeByIdHandler : IRequestHandler<GetCompanyTypeByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetCompanyTypeByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetCompanyTypeByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetCompanyTypeById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<CompanyTypeDto>());
    }
}