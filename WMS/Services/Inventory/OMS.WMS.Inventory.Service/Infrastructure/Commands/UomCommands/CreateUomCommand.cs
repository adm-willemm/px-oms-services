using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.UomCommands;

public class CreateUomCommand : IRequest<OMSResponse>
{
    public UOMDto CreateUomInputModel { get; }

    public CreateUomCommand(UOMDto model)
    {
        CreateUomInputModel = model;
    }
}
