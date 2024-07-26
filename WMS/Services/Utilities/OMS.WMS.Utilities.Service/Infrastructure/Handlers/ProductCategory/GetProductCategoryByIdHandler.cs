using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetProductCategoryByIdHandler : IRequestHandler<GetProductCategoryByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetProductCategoryByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetProductCategoryByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetProductCategoryById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<ProductCategoryDto>());
    }
}