using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using System.Data;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCaseByIdCommandHandler : IRequestHandler<GetCaseByIdQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCaseByIdCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCaseByIdQuery command, CancellationToken cancellationToken)
    {
        var multi = await _getQuery.GetMultipleAsync(
            CaseQueryConstants.GetCrmCaseById, new
            {
                command.CaseId
            });

        // Load main result set
        var (crmCase,
            crmDistributorDetails,
            crmCasecrmCaseAssignedToTeam,
            crmCaseAssignedToUser,
            crmCaseDocuments,
            crmCaseNotes,
            crmCaseStatusChanges) =
                (
                    multi.Read<CrmCaseOutputModel?>().GetOne(),
                    multi.Read<DistributorDetailsModel?>().GetOne(),
                    multi.Read<CRMCaseAssignedToTeamModel?>().GetOne(),
                    multi.Read<CRMCaseAssignedToUserModel?>().GetOne(),
                    multi.Read<CRMCaseDocumentModel>().ToList(),
                    multi.Read<CRMCaseNoteModel>().ToList(),
                    multi.Read<CRMCaseStatusChangeModel>().ToList()
                );

        if (crmCase.IsNotNull())
        {
            crmCase.DistributorDetails = crmDistributorDetails;
            crmCase.CRMCaseAssignedToTeam = crmCasecrmCaseAssignedToTeam;
            crmCase.CRMCaseAssignedToUser = crmCaseAssignedToUser;
            crmCase.CRMCaseDocuments = crmCaseDocuments;
            crmCase.CRMCaseNotes = crmCaseNotes;
            crmCase.CRMCaseStatusChanges = crmCaseStatusChanges;
        }

        return OMSResponse.CustomExistsResponse(crmCase);
    }
}

