
using Azure;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Enums;
using OMS.WMS.Utilities.Service.Models;
using OMS.WMS.Utilities.Service.Query;
using Mapster;
using OMS.WMS.Utilities.Query;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class GetRoleClaimsHandler : IRequestHandler<GetRoleClaimsQuery, OMSResponse>
{
    private readonly Services.IPersonAccessService _personAccessService;

    public GetRoleClaimsHandler(Services.IPersonAccessService personAccessService)
    {
        _personAccessService = personAccessService;
    }

    public async Task<OMSResponse> Handle(GetRoleClaimsQuery command, CancellationToken cancellationToken)
    {
        var response = await _personAccessService.GetRoleClaims(command.roleName, command.connectionString);        
        return OMSResponse.CustomExistsResponse(response);
    }
    
}
