using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetTitleHandler : IRequestHandler<GetTitleQuery, OMSResponse>
{
    private readonly IPersonService _personService;    

    public GetTitleHandler(IPersonService companyService)
    {
        _personService = companyService;
    }

    public async Task<OMSResponse> Handle(GetTitleQuery request, CancellationToken cancellationToken)
    {
        var data = await _personService.GetTitles();
        return OMSResponse.CustomExistsResponse(data);
    }
}