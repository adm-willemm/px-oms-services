using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Responses;
using System.Data;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCaseByIdCommandHandler : IRequestHandler<GetCaseByIdCommand, CrmCaseOutputModel> 
{
    private readonly IGetQuery _getQuery;

    public GetCaseByIdCommandHandler( 
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<CrmCaseOutputModel> Handle(GetCaseByIdCommand command, CancellationToken cancellationToken)
    {
        var multi = await _getQuery.GetMultipleAsync(
            StoredProcedureConstants.SP_GetCrmCaseById, 
            command.CaseId, 
            commandType: CommandType.StoredProcedure);

        // Load main result set
        var (crmCase,
            crmCaseAssignedToTeams,
            crmCaseAssignedToUsers,
            crmCaseDocuments,
            crmCaseNotes,
            crmCaseStatuses,
            crmCaseStatusChanges) =
                (
                    multi.Read<CrmCaseOutputModel>().FirstOrDefault(),
                    multi.Read<CRMCaseAssignedToTeamModel>().ToList(),
                    multi.Read<CRMCaseAssignedToUserModel>().ToList(),
                    multi.Read<CRMCaseDocumentModel>().ToList(),
                    multi.Read<CRMCaseNoteModel>().ToList(),
                    multi.Read<CRMCaseStatusModel>().ToList(),
                    multi.Read<CRMCaseStatusChangeModel>().ToList()
                );

        return crmCase;
    }
}

