using OMS.WMS.Inventory.Service.Infrastructure.Queries.UomQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.UomHandlers;

public class GetUomByIdCommandHandler : IRequestHandler<GetUomByIdQuery, OMSResponse>
{
    private readonly IUomService _uomService;

    public GetUomByIdCommandHandler(IUomService uomService)
    {
        _uomService = uomService;
    }

    public async Task<OMSResponse> Handle(GetUomByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _uomService.GetUomByIdAsync(query.UomId);
        var mappedData = data?.Adapt<UomOutputModel>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

