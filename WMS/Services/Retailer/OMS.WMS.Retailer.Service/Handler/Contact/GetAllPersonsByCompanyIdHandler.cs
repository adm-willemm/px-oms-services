using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Contacts;

namespace OMS.WMS.Retailer.Service.Handler.Contact;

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
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<PersonDto>>());
    }
}