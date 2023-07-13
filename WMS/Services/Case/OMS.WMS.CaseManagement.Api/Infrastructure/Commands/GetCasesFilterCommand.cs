using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class GetCasesFilterCommand : IRequest<List<CrmCaseOutputModel>>
{
    public GetCaseByFiltersInputModel CaseFilterRequest { get; }

    public GetCasesFilterCommand(GetCaseByFiltersInputModel model)
    {
        CaseFilterRequest = model;
    }
}
