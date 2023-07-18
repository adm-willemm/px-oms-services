using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

public class GetCaseByIdCommand : IRequest<OMSResponse>
{
    public string CaseId { get; }

    public GetCaseByIdCommand(string caseId)
    {
        CaseId = caseId;
    }
}
