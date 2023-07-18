using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class GetAllCrmTeamMembersCommand : IRequest<OMSResponse> 
{
    public Guid TeamId { get; set; }
    public GetAllCrmTeamMembersCommand(Guid teamId)
    {
        TeamId = teamId;
    }
} 
 