using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetContactDetailByIdHandler : IRequestHandler<GetContactDetailByIdQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetContactDetailByIdHandler(IPersonService companyService)
    {
        _personService = companyService;
    }

    public async Task<OMSResponse> Handle(GetContactDetailByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _personService.GetContactDetailById(query.Id);
        return OMSResponse.CustomExistsResponse(data);
    }
}