using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Retailer.Service.Query.General;

namespace OMS.WMS.Retailer.Service.Handler.Contact;

public class GetRegionsHandler : IRequestHandler<GetRegionsQuery, OMSResponse>
{
    private readonly IContactService _contactService;
    public GetRegionsHandler(IContactService contactService)
    {
        _contactService = contactService;
    }
    public async Task<OMSResponse> Handle(GetRegionsQuery request, CancellationToken cancellationToken)
    {
        var response = await _contactService.GetRegions();
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<RegionDto>>());
    }
}
