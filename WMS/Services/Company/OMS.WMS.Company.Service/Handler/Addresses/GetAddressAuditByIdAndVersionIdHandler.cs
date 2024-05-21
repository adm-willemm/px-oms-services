using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetAddressAuditByIdAndVersionIdHandler : IRequestHandler<GetAddressAuditByIdAndVersionIdQuery, OMSResponse>
{
    private readonly IContactService _contactService;

    public GetAddressAuditByIdAndVersionIdHandler(IContactService contactService)
    {
        _contactService = contactService;
    }

    public async Task<OMSResponse> Handle(GetAddressAuditByIdAndVersionIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _contactService.GetAddressAuditByIdAndVersionId(query.Id, query.VersionId);
        return OMSResponse.CustomExistsResponse(data);
    }
}