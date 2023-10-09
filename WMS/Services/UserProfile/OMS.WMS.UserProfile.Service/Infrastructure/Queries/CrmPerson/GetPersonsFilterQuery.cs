using OMS.WMS.UserProfile.Service.Models.Input;

namespace OMS.WMS.UserProfile.Service.Infrastructure.Queries.CrmPerson;

public class GetPersonsFilterQuery : IRequest<OMSResponse>
{
    public GetPersonsByFiltersInputModel Model { get; set; }
    public GetPersonsFilterQuery(GetPersonsByFiltersInputModel model)
    {
        Model = model;
    }
}
