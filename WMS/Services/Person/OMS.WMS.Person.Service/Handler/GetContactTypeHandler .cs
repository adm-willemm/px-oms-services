using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetContactTypeHandler : IRequestHandler<GetContactTypeQuery, OMSResponse>
{
    private readonly IPersonService _personService;    

    public GetContactTypeHandler(IPersonService personService)
    {
        _personService = personService;
    }

    public async Task<OMSResponse> Handle(GetContactTypeQuery request, CancellationToken cancellationToken)
    {
        var data = await _personService.GetContactTypes();
        return OMSResponse.CustomExistsResponse(data);
    }
}