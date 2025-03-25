using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetPersonAuditByIdAndVersionIdHandler : IRequestHandler<GetPersonAuditByIdAndVersionIdQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetPersonAuditByIdAndVersionIdHandler(IPersonService companyService)
    {
        _personService = companyService;
    }

    public async Task<OMSResponse> Handle(GetPersonAuditByIdAndVersionIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _personService.GetPersonAuditByIdAndVersionId(query.Id, query.VersionId);
        return OMSResponse.CustomExistsResponse(data);
    }
}