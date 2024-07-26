using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetUOMCategoryByIdHandler : IRequestHandler<GetUOMCategoryByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetUOMCategoryByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetUOMCategoryByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetUOMCategoryById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<UOMCategoryDto>());
    }
}