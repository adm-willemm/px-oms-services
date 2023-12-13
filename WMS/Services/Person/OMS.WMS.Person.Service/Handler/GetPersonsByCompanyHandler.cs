using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetPersonsByCompanyHandler : IRequestHandler<GetPersonsByCompanyQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetPersonsByCompanyHandler(IPersonService companyService)
    {
        _personService = companyService;
    }

    public async Task<OMSResponse> Handle(GetPersonsByCompanyQuery query, CancellationToken cancellationToken)
    {
        var data = await _personService.GetPersonsByCompany(query.companyId);
        return OMSResponse.CustomExistsResponse(data);
    }
}