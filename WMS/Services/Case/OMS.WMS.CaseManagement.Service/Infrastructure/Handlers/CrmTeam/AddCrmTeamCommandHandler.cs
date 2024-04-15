using BuildingBlocks.Domain.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class AddCrmTeamCommandHandler : IRequestHandler<AddCrmTeamCommand, OMSResponse>
{
    private readonly ICrmTeamService _crmTeamService;
    public AddCrmTeamCommandHandler(ICrmTeamService crmTeamService)
    {
        _crmTeamService = crmTeamService;
    }

    public async Task<OMSResponse> Handle(AddCrmTeamCommand command, CancellationToken cancellationToken)
    {
        var existingCrmTeam = await _crmTeamService.GetCrmTeamByNameAsync(command.AddCrmTeamInputModel.Description);

        if (existingCrmTeam.IsNotNull())
            return OMSResponse.RecordExistsConflictResponse(existingCrmTeam, "Team with same name already exists!");

        command.AddCrmTeamInputModel.Id = Guid.NewGuid();
        command.AddCrmTeamInputModel.Created = DateTimeOffset.Now;
        command.AddCrmTeamInputModel.Modified = DateTimeOffset.Now;
        var operation = await _crmTeamService.AddCrmTeamAsync(command.AddCrmTeamInputModel.Adapt<CRMTeam>());
        return OMSResponse.CreateResponse(operation);
    }
}

