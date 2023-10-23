using OMS.WMS.Inventory.Service.Infrastructure.Queries.UomQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.UomHandlers;

public class GetUomByCategoryIdCommandHandler : IRequestHandler<GetUomByCategoryIdQuery, OMSResponse>
{
    private readonly IUomService _uomService;

    public GetUomByCategoryIdCommandHandler(IUomService uomService)
    {
        _uomService = uomService;
    }
     
    public async Task<OMSResponse> Handle(GetUomByCategoryIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _uomService.GetUomByCategoryIdAsync(query.UomCategoryId);
        var mappedData = data?.Adapt<UomOutputModel>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
} 

