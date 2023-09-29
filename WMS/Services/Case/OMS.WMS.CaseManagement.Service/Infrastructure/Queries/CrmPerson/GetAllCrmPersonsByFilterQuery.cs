using OMS.WMS.CaseManagement.Service.Models.Input;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmPerson;

public class GetAllCrmPersonsByFilterQuery : IRequest<OMSResponse>
{
    public GetCrmPersonsByFiltersInputModel Model { get; set; }
    public GetAllCrmPersonsByFilterQuery(GetCrmPersonsByFiltersInputModel model)
    {
        Model = model;
    }
}
