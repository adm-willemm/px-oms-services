using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetContactDetailTypesHandler : IRequestHandler<GetContactDetailTypesQuery, OMSResponse>
{
    private readonly IPersonService _personService;    

    public GetContactDetailTypesHandler(IPersonService personService)
    {
        _personService = personService;
    }

    public async Task<OMSResponse> Handle(GetContactDetailTypesQuery request, CancellationToken cancellationToken)
    {
        var data = await _personService.GetContactDetailTypes();
        return OMSResponse.CustomExistsResponse(data);
    }
}