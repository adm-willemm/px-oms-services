using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Company.Service.Core.Interfaces;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetAllTemplateNameHandler : IRequestHandler<GetAllTemplateNameQuery, OMSResponse>
{
    private readonly IRetailerUtilityService _utilityService;
    public GetAllTemplateNameHandler(IRetailerUtilityService utilityService)
    {
        _utilityService = utilityService;
    }

    public async Task<OMSResponse> Handle(GetAllTemplateNameQuery query, CancellationToken cancellationToken)
    {
        var response = await _utilityService.GetAllTemplateName();
        return OMSResponse.CustomExistsResponse(response);
    }
}