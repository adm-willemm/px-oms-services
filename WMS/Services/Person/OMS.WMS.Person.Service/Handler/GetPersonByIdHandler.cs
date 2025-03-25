using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetPersonByIdHandler : IRequestHandler<GetPersonByIdQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetPersonByIdHandler(IPersonService companyService)
    {
        _personService = companyService;
    }

    public async Task<OMSResponse> Handle(GetPersonByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _personService.GetPersonById(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}