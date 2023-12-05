using OMS.WMS.UserProfile.Service.Infrastructure.Queries.CrmPerson;
using OMS.WMS.UserProfile.Service.Models.Output;

namespace OMS.WMS.UserProfile.Service.Infrastructure.Handlers.CrmPerson;

public class GetPersonsByFilterCommandHandler : IRequestHandler<GetPersonsFilterQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetPersonsByFilterCommandHandler(IPersonService personService)
    {
        _personService = personService;
    }

    public async Task<OMSResponse> Handle(GetPersonsFilterQuery query, CancellationToken cancellationToken)
    {
        var personsPaginatedData = new PersonsOutputPaginatedData(); 
        var data = await _personService.GetAllCrmPersonsByFilterAsync(query.Model);
        var mappedData = data.EntityData.Adapt(personsPaginatedData.PersonsData);

       PersonsOutputPaginatedData pagedData = new()
        {
            TotalPersons = data.TotalCount,
            PersonsData =mappedData
        };

        var details = PagedList<PersonsOutputModel>.Create(mappedData!, query.Model.PageNumber, query.Model.PageSize, pagedData.TotalPersons);

        if (details.IsNull())
        {
            return OMSResponse.CustomExistsResponse(details);
        }

        pagedData.TotalPages = details.TotalPages;
        pagedData.TotalPersons = details.TotalCount;
        pagedData.CurrentPage = details.CurrentPage;
        pagedData.PageSize = details.PageSize;

        pagedData.PersonsData!.SortByProperty(c => c.FirstName, sortBy: query.Model.SortBy);
        return OMSResponse.CustomExistsResponse(pagedData);
    }

}

