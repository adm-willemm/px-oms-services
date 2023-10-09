using OMS.WMS.UserProfile.Service.Infrastructure.Queries.CrmPerson;
using OMS.WMS.UserProfile.Service.Models.Output;

namespace OMS.WMS.UserProfile.Service.Infrastructure.Handlers.Person;

public class GetPersonByIdCommandHandler : IRequestHandler<GetPersonByIdQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetPersonByIdCommandHandler(IPersonService personService)
    {
        _personService = personService; 
    }

    public async Task<OMSResponse> Handle(GetPersonByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _personService.GetPersonByIdAsync(query.PersonId);
        var mappedData = data?.Adapt<PersonsOutputModel>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

