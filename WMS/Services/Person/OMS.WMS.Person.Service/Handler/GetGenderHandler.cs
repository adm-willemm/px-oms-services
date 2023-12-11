using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetGenderHandler : IRequestHandler<GetGenderQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetGenderHandler(IPersonService companyService)
    {
        _personService = companyService;
    }

    public async Task<OMSResponse> Handle(GetGenderQuery query, CancellationToken cancellationToken)
    {
        var data = await _personService.GetGenders();
        return OMSResponse.CustomExistsResponse(data);
    }
}