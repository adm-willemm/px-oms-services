using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public record GetCasesFilterQuery : IRequest<OMSResponse>
{
    public GetCaseByFiltersInputModel CaseFilterRequest { get; }

    public GetCasesFilterQuery(GetCaseByFiltersInputModel model)
    {
        CaseFilterRequest = model;
    }
}
