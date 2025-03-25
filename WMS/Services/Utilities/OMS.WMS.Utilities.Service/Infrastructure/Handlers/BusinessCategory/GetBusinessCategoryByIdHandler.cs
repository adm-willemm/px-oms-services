using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetBusinessCategoryByIdHandler : IRequestHandler<GetBusinessCategoryByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetBusinessCategoryByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetBusinessCategoryByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetBusinessCategoryById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<BusinessCategoryDto>());
    }
}