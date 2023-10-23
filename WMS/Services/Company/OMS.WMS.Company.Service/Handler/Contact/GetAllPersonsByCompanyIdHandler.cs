using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.Contacts;

namespace OMS.WMS.Company.Service.Handler.Contact;

public class GetAllPersonsByCompanyIdHandler : IRequestHandler<GetAllPersonsByCompanyIdQuery, OMSResponse>
{
    private readonly IContactService _contactService;
    public GetAllPersonsByCompanyIdHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(GetAllPersonsByCompanyIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _contactService.GetAllPersonsByCompanyId(query.CompanyId, query.Page, query.PageSize);
        return OMSResponse.CustomExistsResponse(response.Adapt<List<PersonDto>>());
    }
}