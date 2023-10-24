using OMS.WMS.Inventory.Service.Infrastructure.Queries.UomQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Uom.Service.Infrastructure.Handlers.UomHandlers;

public class GetUomsFilterCommandHandler : IRequestHandler<GetUomByFiltersQuery, OMSResponse>
{
    private readonly IUomService _uomService;

    public GetUomsFilterCommandHandler(IUomService uomService)
    {
        _uomService = uomService;
    }

    public async Task<OMSResponse> Handle(GetUomByFiltersQuery query, CancellationToken cancellationToken)
    {
        var uomPaginatedData = new UomOutputPaginatedData();
        var data = await _uomService.GetUomsByFilterAsync(query.UomFiltersInput);
        var mappedData = data.EntityData.Adapt(uomPaginatedData.UomData);

        UomOutputPaginatedData pagedData = new()
        {
            TotalUoms = data.TotalCount,
            UomData = mappedData
        };

        var details = PagedList<UomOutputModel>.Create(mappedData!, query.UomFiltersInput.PageNumber, query.UomFiltersInput.PageSize, pagedData.TotalUoms);


        if (details.IsNull())
        {
            return OMSResponse.CustomExistsResponse(details);
        }

        pagedData.TotalPages = details.TotalPages;
        pagedData.TotalUoms = details.TotalCount;
        pagedData.CurrentPage = details.CurrentPage;
        pagedData.PageSize = details.PageSize;

        pagedData.UomData!.SortByProperty(c => c.Created, sortBy: query.UomFiltersInput.SortBy);
        return OMSResponse.CustomExistsResponse(pagedData);
    }
}

