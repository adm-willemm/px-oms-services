
namespace OMS.WMS.Company.Service.Handler.Contact;

using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

public class GetAllPersonsHandler : IRequestHandler<GetAllPersonsQuery, OMSResponse>
{
    private readonly IContactService _contactService;

    public GetAllPersonsHandler(IContactService contactService)
    {
        _contactService = contactService;
    }
    public async Task<OMSResponse> Handle(GetAllPersonsQuery query, CancellationToken token = default)
    {
        var response = await _contactService.GetAllPersons(query.pagination, query.Filter, token);
        var data = response.EntityData?.Adapt<List<BuildingBlocks.Domain.Models.PersonDto>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Persons = data,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.pagination.PageSize)
                    });
    }
}