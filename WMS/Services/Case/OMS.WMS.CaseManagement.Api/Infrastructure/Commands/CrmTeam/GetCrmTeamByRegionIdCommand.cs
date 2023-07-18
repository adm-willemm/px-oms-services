using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class GetCrmTeamByRegionIdCommand : IRequest<OMSResponse>
{
    public Guid RegionId { get; } 

    public GetCrmTeamByRegionIdCommand(Guid regionId)
    { 
        RegionId = regionId;
    }
}
