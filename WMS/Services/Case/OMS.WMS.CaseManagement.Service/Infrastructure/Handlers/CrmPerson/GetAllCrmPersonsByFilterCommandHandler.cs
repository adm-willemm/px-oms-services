using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmPerson;
using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmPerson;

public class GetAllCrmPersonsByFilterCommandHandler : IRequestHandler<GetAllCrmPersonsByFilterQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetAllCrmPersonsByFilterCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetAllCrmPersonsByFilterQuery command, CancellationToken cancellationToken)
    {
        var data = await _getQuery.GetFilterAsync<CrmPersonsOutputModel>(
                CaseQueryConstants.GetAllCrmPersonsByFilters, command.Model
                );

        CrmPersonsOutputPaginatedData pagedData = new()
        {
            CrmPersonsData = data.ToList()!
        };

        var details = PagedList<CrmPersonsOutputModel>.Create(data!, command.Model.PageNumber, command.Model.PageSize);

        if (details.IsNull())
        {
            return OMSResponse.CustomExistsResponse(details);
        }

        pagedData.TotalPages = details.TotalPages;
        pagedData.TotalPersons = details.TotalCount;
        pagedData.CurrentPage = details.CurrentPage;
        pagedData.PageSize = details.PageSize;

        pagedData.CrmPersonsData.SortByProperty(c => c.FirstName, sortBy: command.Model.SortBy);

        return OMSResponse.CustomExistsResponse(pagedData);
    }
}

