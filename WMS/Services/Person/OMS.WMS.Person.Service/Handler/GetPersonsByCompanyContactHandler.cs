using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetPersonsByCompanyContactHandler : IRequestHandler<GetPersonsByCompanyContactQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetPersonsByCompanyContactHandler(IPersonService companyService)
    {
        _personService = companyService;
    }

    public async Task<OMSResponse> Handle(GetPersonsByCompanyContactQuery query, CancellationToken cancellationToken)
    {
        var data = await _personService.GetPersonsByCompanyContact(query.companyId);
        return OMSResponse.CustomExistsResponse(data);
    }
}