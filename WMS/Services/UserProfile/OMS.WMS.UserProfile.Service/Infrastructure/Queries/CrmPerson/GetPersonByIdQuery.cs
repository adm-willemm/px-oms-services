namespace OMS.WMS.UserProfile.Service.Infrastructure.Queries.CrmPerson;

public record GetPersonByIdQuery : IRequest<OMSResponse>
{
    public Guid PersonId { get; }

    public GetPersonByIdQuery(Guid personId)
    {
        PersonId = personId;
    }
}
