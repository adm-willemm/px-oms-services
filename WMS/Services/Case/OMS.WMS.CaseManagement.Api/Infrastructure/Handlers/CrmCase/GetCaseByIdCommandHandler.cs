using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;
using System.Data;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCaseByIdCommandHandler : IRequestHandler<GetCaseByIdCommand, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCaseByIdCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCaseByIdCommand command, CancellationToken cancellationToken)
    {
        var multi = await _getQuery.GetMultipleAsync(
            CaseQueries.GetCrmCaseById,
            new
            {
                command.CaseId
            },
            commandType: CommandType.StoredProcedure); ;

        // Load main result set
        var (crmCase,
            crmDistributorDetails,
            crmCasecrmCaseAssignedToTeam,
            crmCaseAssignedToUser,
            crmCaseDocuments,
            crmCaseNotes,
            crmCaseStatus,
            crmCaseStatusChanges) =
                (
                    multi.Read<CrmCaseOutputModel?>().GetOne(),
                    multi.Read<DistributorDetailsModel?>().GetOne(),
                    multi.Read<CRMCaseAssignedToTeamModel?>().GetOne(),
                    multi.Read<CRMCaseAssignedToUserModel?>().GetOne(),
                    multi.Read<CRMCaseDocumentModel>().ToList(),
                    multi.Read<CRMCaseNoteModel>().ToList(),
                    multi.Read<CRMCaseStatusModel?>().GetOne(),
                    multi.Read<CRMCaseStatusChangeModel>().ToList()
                );

        if (crmCase.IsNotNull())
        {
            crmCase.DistributorDetails = crmDistributorDetails;
            crmCase.CRMCaseAssignedToTeam = crmCasecrmCaseAssignedToTeam;
            crmCase.CRMCaseAssignedToUser = crmCaseAssignedToUser;
            crmCase.CRMCaseDocuments = crmCaseDocuments;
            crmCase.CRMCaseNotes = crmCaseNotes;
            crmCase.CRMCaseStatus = crmCaseStatus;
            crmCase.CRMCaseStatusChanges = crmCaseStatusChanges;
        }

        return OMSResponse.CustomExistsResponse(crmCase);
    }
}

