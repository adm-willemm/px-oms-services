using BuildingBlocks.Domain.Models.Response;
using MediatR;
using OMS.WMS.Person.Service.Core.Interfaces;
using OMS.WMS.Person.Service.Query;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class GetDesignationHandler : IRequestHandler<GetDesignationQuery, OMSResponse>
{
    private readonly IPersonService _personService;

    public GetDesignationHandler(IPersonService companyService)
    {
        _personService = companyService;
    }

    public async Task<OMSResponse> Handle(GetDesignationQuery request, CancellationToken cancellationToken)
    {
        var data = await _personService.GetDesignations();
        return OMSResponse.CustomExistsResponse(data);
    }
}