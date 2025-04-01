using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetAllActiveDriversHandler : IRequestHandler<GetAllActiveDriversQuery, OMSResponse>
{
    private readonly IPersonService _personService;    

    public GetAllActiveDriversHandler(IPersonService personService)
    {
        _personService = personService;
    }

    public async Task<OMSResponse> Handle(GetAllActiveDriversQuery request, CancellationToken cancellationToken)
    {
        var data = await _personService.GetAllActiveDrivers();
        return OMSResponse.CustomExistsResponse(data);
    }
}