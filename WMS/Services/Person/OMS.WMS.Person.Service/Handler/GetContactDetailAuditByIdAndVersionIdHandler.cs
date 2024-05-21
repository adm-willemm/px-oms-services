using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetContactDetailAuditByIdAndVersionIdHandler : IRequestHandler<GetContactDetailAuditByIdAndVersionIdQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetContactDetailAuditByIdAndVersionIdHandler(IPersonService companyService)
    {
        _personService = companyService;
    }

    public async Task<OMSResponse> Handle(GetContactDetailAuditByIdAndVersionIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _personService.GetContactDetailAuditByIdAndVersionId(query.Id, query.VersionId);
        return OMSResponse.CustomExistsResponse(data);
    }
}