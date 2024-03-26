
using Mapster;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetPersonsHandler : IRequestHandler<GetPersonsQuery, OMSResponse>
{
    private readonly Services.IPersonAccessService _personAccessService;

    public GetPersonsHandler(Services.IPersonAccessService personAccessSvc)
    {
        _personAccessService = personAccessSvc;
    }

    public async Task<OMSResponse> Handle(GetPersonsQuery query, CancellationToken token)
    {
        var response = await _personAccessService.GetPersons(query.request, token);
        var data = response.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.PersonDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Persons = data,
                        CurrentPage = query.request.Pagination.Page,
                        PageSize = query.request.Pagination.PageSize,
                        OrderBy = query.request.Pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.request.Pagination.PageSize)
                    });
    }
}
