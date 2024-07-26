using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetTemplateNameByIdHandler : IRequestHandler<GetTemplateNameByIdQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetTemplateNameByIdHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetTemplateNameByIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetTemplateNameById(query.Id);
        return OMSResponse.CustomExistsResponse(response.Adapt<TemplateNameDto>());
    }
}