
namespace OMS.WMS.Person.Service.Handler.Person;

using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using Mapster;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

public class GetAllPersonsHandler : IRequestHandler<Query.GetAllPersonsQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetAllPersonsHandler(IPersonService companyService)
    {
        _personService = companyService;
    }    

    public async Task<OMSResponse> Handle(GetAllPersonsQuery request, CancellationToken cancellationToken)
    {
        var response = await _personService.GetAllPersons(request.pagination, request.Filter, cancellationToken);
        var data = response.EntityData?.Adapt<List<PersonDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Companies = data,
                        CurrentPage = request.pagination.Page,
                        PageSize = request.pagination.PageSize,
                        OrderBy = request.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)request.pagination.PageSize)
                    });
    }
}