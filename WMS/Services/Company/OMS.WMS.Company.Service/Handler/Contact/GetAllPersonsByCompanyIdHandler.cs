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

    public async Task<OMSResponse> Handle(GetAllPersonsByCompanyIdQuery request, CancellationToken cancellationToken)
    {
        var response = await _contactService.GetAllPersonsByCompanyId(request.CompanyId, request.Page, request.PageSize);
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<PersonDto>>());
    }
}