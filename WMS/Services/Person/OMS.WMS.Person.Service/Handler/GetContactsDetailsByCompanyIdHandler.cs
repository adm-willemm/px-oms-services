using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetContactsDetailsByCompanyIdHandler : IRequestHandler<GetContactsDetailsByCompanyIdQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetContactsDetailsByCompanyIdHandler(IPersonService companyService)
    {
        _personService = companyService;
    }

    public async Task<OMSResponse> Handle(GetContactsDetailsByCompanyIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _personService.GetContactsDetailsByCompanyId(query.companyId);
        return OMSResponse.CustomExistsResponse(data);
    }
}