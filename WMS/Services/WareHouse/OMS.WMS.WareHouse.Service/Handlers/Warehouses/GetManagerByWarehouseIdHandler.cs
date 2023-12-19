using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class GetManagerByWarehouseIdHandler : IRequestHandler<GetManagerByWarehouseIdQuery, OMSResponse>
{
    private readonly IPersonService _personService;
    public GetManagerByWarehouseIdHandler(IPersonService personService)
    {
        _personService = personService;  
    }

    public async Task<OMSResponse> Handle(GetManagerByWarehouseIdQuery request, CancellationToken cancellationToken)
    {                
        var result = await _personService.GetManagerByWarehouseId(request.WarehouseId);
            return OMSResponse.CustomExistsResponse(result.Adapt<PersonDto>());
        
       
    }
}