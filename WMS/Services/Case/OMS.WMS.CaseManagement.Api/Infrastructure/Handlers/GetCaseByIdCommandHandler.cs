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
            new
            {
                command.CaseId
            },
            commandType: CommandType.StoredProcedure);;

        // Load main result set
        var (crmCase,
            crmCasecrmCaseAssignedToTeam,
            crmCaseAssignedToUser,
            crmCaseDocuments,
            crmCaseNotes,
            crmCaseStatus,
            crmCaseStatusChanges) =
                (
                    multi.Read<CrmCaseOutputModel>().FirstOrDefault(),
                    multi.Read<CRMCaseAssignedToTeamModel>().FirstOrDefault(),
                    multi.Read<CRMCaseAssignedToUserModel>().FirstOrDefault(),
                    multi.Read<CRMCaseDocumentModel>().ToList(),
                    multi.Read<CRMCaseNoteModel>().ToList(),
                    multi.Read<CRMCaseStatusModel>().FirstOrDefault(),
                    multi.Read<CRMCaseStatusChangeModel>().ToList()
                );

        crmCase.CRMCaseAssignedToTeam = crmCasecrmCaseAssignedToTeam;
        crmCase.CRMCaseAssignedToUser = crmCaseAssignedToUser;
        crmCase.CRMCaseDocuments = crmCaseDocuments;
        crmCase.CRMCaseNotes = crmCaseNotes;
        crmCase.CRMCaseStatus = crmCaseStatus;
        crmCase.CRMCaseStatusChanges = crmCaseStatusChanges;

        return crmCase;
    }
}

