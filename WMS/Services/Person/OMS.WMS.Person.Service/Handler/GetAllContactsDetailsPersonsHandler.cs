
namespace OMS.WMS.Person.Service.Handler.Person;

using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

public class GetAllContactsDetailsPersonsHandler : IRequestHandler<Query.GetAllContactsDetailsPersonsQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetAllContactsDetailsPersonsHandler(IPersonService companyService)
    {
        _personService = companyService;
    }    

    public async Task<OMSResponse> Handle(GetAllContactsDetailsPersonsQuery request, CancellationToken cancellationToken)
    {
        var response = await _personService.GetAllContactsDetailsPersons(request.pagination, request.Filter, cancellationToken);
        var data = response.EntityData;

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = data,
                        CurrentPage = request.pagination.Page,
                        PageSize = request.pagination.PageSize,
                        OrderBy = request.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)request.pagination.PageSize)
                    });
    }
}