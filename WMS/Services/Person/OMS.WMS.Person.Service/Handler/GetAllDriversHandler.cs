using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetAllDriversHandler : IRequestHandler<GetAllDriversQuery, OMSResponse>
{
    private readonly IPersonService _personService;    

    public GetAllDriversHandler(IPersonService personService)
    {
        _personService = personService;
    }

    public async Task<OMSResponse> Handle(GetAllDriversQuery request, CancellationToken cancellationToken)
    {
        var data = await _personService.GetAllDrivers();
        return OMSResponse.CustomExistsResponse(data);
    }
}