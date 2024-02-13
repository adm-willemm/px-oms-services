

using Azure;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetPersonAccessListHandler : IRequestHandler<GetPersonAccessListQuery, OMSResponse>
{
    private readonly Services.IPersonAccessService _personAccessService;

    public GetPersonAccessListHandler(Services.IPersonAccessService personAccessSvc)
    {
        _personAccessService = personAccessSvc;
    }

    public async Task<OMSResponse> Handle(GetPersonAccessListQuery query, CancellationToken token)
    {
        var response = await _personAccessService.GetAccessListForPerson(query.request, token);

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Persons = response.EntityData,
                        CurrentPage = query.request.Pagination.Page,
                        PageSize = query.request.Pagination.PageSize,
                        OrderBy = query.request.Pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.request.Pagination.PageSize)
                    });
    }
}
