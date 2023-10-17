using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Service.Handler.Contact;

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
        return OMSResponse.CustomExistsResponse(JsonConverterExtension.ReformedJson(response).Adapt<List<RegionDto>>());
    }
}
