using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.Contacts;

namespace OMS.WMS.Retailer.Service.Handler.Contact;

public class GetContactTypesHandler : IRequestHandler<GetContactTypesQuery, OMSResponse>
{
    private readonly IContactService _contactService;
    public GetContactTypesHandler(IContactService contactService)
    {
        _contactService = contactService; 
    }

    public async Task<OMSResponse> Handle(GetContactTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _contactService.GetContactTypes();
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);
        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<ContactTypeDto>>());
    }
}