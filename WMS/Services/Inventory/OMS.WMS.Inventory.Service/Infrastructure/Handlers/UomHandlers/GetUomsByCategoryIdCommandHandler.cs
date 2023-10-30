using OMS.WMS.Inventory.Service.Infrastructure.Queries.UomQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.UomHandlers;

public class GetUomsByCategoryIdCommandHandler : IRequestHandler<GetUomsByCategoryIdQuery, OMSResponse>
{
    private readonly IUomService _uomService;

    public GetUomsByCategoryIdCommandHandler(IUomService uomService)
    {
        _uomService = uomService;
    }
     
    public async Task<OMSResponse> Handle(GetUomsByCategoryIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _uomService.GetUomsByCategoryIdAsync(query.UomCategoryId);
        var mappedData = data?.Adapt<List<UomOutputModel>>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
} 

